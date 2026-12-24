package com.example.data.repository

import com.example.data.local.PendingOrderLineEntity
import com.example.data.local.QueueStatus
import com.example.data.local.WaiterDao
import com.example.data.local.toDto
import com.example.data.local.toEntity
import com.example.data.model.ApiResult
import com.example.data.model.CategoryDto
import com.example.data.model.HealthResponse
import com.example.data.model.OrderLineDto
import com.example.data.model.LoginRequest
import com.example.data.model.LoginResponse
import com.example.data.model.ProductDto
import com.example.data.model.TableOrderDto
import com.example.data.model.TableSummaryDto
import com.example.data.model.UpdateOrderLineRequest
import com.example.data.model.UpdateOrderRequest
import com.example.data.remote.ApiClientFactory
import com.example.data.remote.BranchApi
import com.example.data.store.SessionConfig
import com.example.data.store.SettingsStore
import kotlinx.coroutines.CancellationException
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.async
import kotlinx.coroutines.coroutineScope
import kotlinx.coroutines.flow.Flow
import kotlinx.coroutines.flow.map
import kotlinx.coroutines.sync.Mutex
import kotlinx.coroutines.sync.withLock
import kotlinx.coroutines.withContext
import org.json.JSONObject
import retrofit2.Response
import java.io.IOException
import java.net.ConnectException
import java.net.SocketTimeoutException
import java.net.UnknownHostException

sealed interface AddLineOutcome {
    data class Synced(val order: TableOrderDto?) : AddLineOutcome
    data class QueuedOffline(val pendingLine: PendingOrderLineEntity) : AddLineOutcome
    data class Unauthorized(val message: String) : AddLineOutcome
    data class Failed(val message: String) : AddLineOutcome
}

data class QueueSyncSummary(
    val syncedCount: Int = 0,
    val failedCount: Int = 0,
    val remainingCount: Int = 0,
    val hitNetworkError: Boolean = false,
    val hitUnauthorized: Boolean = false
)

data class DualHealthResult(
    val branchHealthy: Boolean,
    val branchMessage: String,
    val cloudHealthy: Boolean,
    val cloudMessage: String
) {
    val bothHealthy: Boolean get() = branchHealthy && cloudHealthy
    val summaryError: String
        get() = when {
            !branchHealthy && !cloudHealthy -> WaiterRepository.TIMEOUT_MESSAGE
            !branchHealthy -> "Branch offline — $branchMessage"
            !cloudHealthy -> "Cloud offline — $cloudMessage"
            else -> "Connected"
        }
}

sealed interface LanConnectOutcome {
    data class Connected(val health: DualHealthResult, val session: LoginResponse) : LanConnectOutcome
    data class HealthFailed(val health: DualHealthResult) : LanConnectOutcome
    data class LanAccessFailed(val health: DualHealthResult, val statusCode: Int, val message: String) : LanConnectOutcome
}

class WaiterRepository(
    private val settingsStore: SettingsStore,
    private val waiterDao: WaiterDao
) {
    companion object {
        const val TIMEOUT_MESSAGE = "Cannot reach PC — check Wi-Fi and firewall ports 5030–5031"
        const val BRANCH_OFFLINE_MESSAGE = "Branch offline"
        const val CLOUD_OFFLINE_MESSAGE = "Cloud offline"
        const val SESSION_EXPIRED_MESSAGE = "Session expired. Reconnect to counter PC."
        val VALID_TABLES: IntRange = 1..8
    }

    val sessionFlow: Flow<SessionConfig> = settingsStore.sessionFlow

    // Reactive Room catalog cache (no Users table — only menu cache + offline cart queue)
    val cachedCategoriesFlow: Flow<List<CategoryDto>> =
        waiterDao.observeCategories().map { list -> list.map { it.toDto() } }

    val cachedProductsFlow: Flow<List<ProductDto>> =
        waiterDao.observeProducts().map { list -> list.map { it.toDto() } }

    val lastCatalogSyncMillisFlow: Flow<Long?> =
        waiterDao.observeLastCatalogSyncMillis()

    val pendingLinesFlow: Flow<List<PendingOrderLineEntity>> =
        waiterDao.observeAllPendingLines()

    val pendingCountFlow: Flow<Int> =
        waiterDao.observePendingCount()

    private val syncMutex = Mutex()

    @Volatile
    private var cachedBranchUrl: String = ""

    @Volatile
    private var cachedToken: String = ""

    @Volatile
    private var cachedBranchApi: BranchApi? = null

    suspend fun recoverStuckQueueItems() = withContext(Dispatchers.IO) {
        waiterDao.resetStuckSyncing()
    }

    suspend fun getSessionSnapshot(): SessionConfig {
        val snap = settingsStore.getSnapshot()
        if (cachedToken.isBlank() && snap.accessToken.isNotBlank()) {
            cachedToken = snap.accessToken
        }
        return snap
    }

    suspend fun saveServerUrls(branchUrl: String, cloudUrl: String) {
        val cleanBranch = ApiClientFactory.normalizeBaseUrl(branchUrl)
        val cleanCloud = ApiClientFactory.normalizeBaseUrl(cloudUrl)
        val previousBranch = getSessionSnapshot().branchBaseUrl
        settingsStore.saveServerUrls(cleanBranch, cleanCloud)
        if (cleanBranch != previousBranch) {
            cachedBranchUrl = ""
            cachedBranchApi = null
            withContext(Dispatchers.IO) {
                waiterDao.clearCategories()
                waiterDao.clearProducts()
            }
        }
    }

    suspend fun clearAuthTokens() {
        cachedToken = ""
        settingsStore.clearSession()
    }

    private suspend fun getBranchApi(): BranchApi? {
        val snap = getSessionSnapshot()
        val url = ApiClientFactory.normalizeBaseUrl(snap.branchBaseUrl)
        if (ApiClientFactory.validateServerUrl(url) != null) return null
        if (snap.accessToken.isNotBlank()) {
            cachedToken = snap.accessToken
        }
        val existing = cachedBranchApi
        if (existing != null && cachedBranchUrl == url) return existing
        val created = ApiClientFactory.createBranchApi(url) { cachedToken }
        cachedBranchUrl = url
        cachedBranchApi = created
        return created
    }

    suspend fun testBranchHealth(overrideBranchUrl: String? = null): ApiResult<HealthResponse> =
        withContext(Dispatchers.IO) {
            val targetUrl = ApiClientFactory.normalizeBaseUrl(
                overrideBranchUrl ?: getSessionSnapshot().branchBaseUrl
            )
            val validationError = ApiClientFactory.validateServerUrl(targetUrl)
            if (validationError != null) {
                return@withContext ApiResult.HttpError(0, validationError)
            }
            val api = ApiClientFactory.createBranchApi(targetUrl) { "" }
            safeCall { api.getHealth() }
        }

    suspend fun testCloudHealth(overrideCloudUrl: String? = null): ApiResult<HealthResponse> =
        withContext(Dispatchers.IO) {
            val targetUrl = ApiClientFactory.normalizeBaseUrl(
                overrideCloudUrl ?: getSessionSnapshot().cloudBaseUrl
            )
            val validationError = ApiClientFactory.validateServerUrl(targetUrl)
            if (validationError != null) {
                return@withContext ApiResult.HttpError(0, validationError)
            }
            val api = ApiClientFactory.createCloudAuthApi(targetUrl)
            safeCall { api.getHealth() }
        }

    suspend fun checkBothHealth(
        overrideBranchUrl: String? = null,
        overrideCloudUrl: String? = null
    ): DualHealthResult = coroutineScope {
        val branchDeferred = async { testBranchHealth(overrideBranchUrl) }
        val cloudDeferred = async { testCloudHealth(overrideCloudUrl) }
        val branchRes = branchDeferred.await()
        val cloudRes = cloudDeferred.await()

        val (bOk, bMsg) = when (branchRes) {
            is ApiResult.Success -> if (branchRes.data.isHealthy) {
                true to "Healthy"
            } else {
                false to "Expected \"Healthy\", got \"${branchRes.data.status.orEmpty()}\""
            }
            is ApiResult.NetworkError -> false to BRANCH_OFFLINE_MESSAGE
            is ApiResult.HttpError -> false to "$BRANCH_OFFLINE_MESSAGE (${branchRes.message})"
            ApiResult.NotFound -> false to "$BRANCH_OFFLINE_MESSAGE (/health 404)"
            is ApiResult.Unauthorized -> false to "$BRANCH_OFFLINE_MESSAGE (401)"
        }

        val (cOk, cMsg) = when (cloudRes) {
            is ApiResult.Success -> if (cloudRes.data.isHealthy) {
                true to "Healthy"
            } else {
                false to "Expected \"Healthy\", got \"${cloudRes.data.status.orEmpty()}\""
            }
            is ApiResult.NetworkError -> false to CLOUD_OFFLINE_MESSAGE
            is ApiResult.HttpError -> false to "$CLOUD_OFFLINE_MESSAGE (${cloudRes.message})"
            ApiResult.NotFound -> false to "$CLOUD_OFFLINE_MESSAGE (/health 404)"
            is ApiResult.Unauthorized -> false to "$CLOUD_OFFLINE_MESSAGE (401)"
        }

        DualHealthResult(
            branchHealthy = bOk,
            branchMessage = bMsg,
            cloudHealthy = cOk,
            cloudMessage = cMsg
        )
    }

    /**
     * Startup flow: GET both /health endpoints. If BOTH succeed, POST {CloudUrl}/api/v1/auth/lan-access
     * with an empty body and store the returned accessToken securely (never in a Users table).
     */
    suspend fun connectWithLanAccess(
        overrideBranchUrl: String? = null,
        overrideCloudUrl: String? = null
    ): LanConnectOutcome = withContext(Dispatchers.IO) {
        val health = checkBothHealth(overrideBranchUrl, overrideCloudUrl)
        if (!health.bothHealthy) {
            return@withContext LanConnectOutcome.HealthFailed(health)
        }
        val targetCloud = ApiClientFactory.normalizeBaseUrl(
            overrideCloudUrl ?: getSessionSnapshot().cloudBaseUrl
        )
        val cloudApi = ApiClientFactory.createCloudAuthApi(targetCloud)
        when (val lanRes = safeCall(isLoginCall = false) { cloudApi.lanAccess() }) {
            is ApiResult.Success -> {
                cachedToken = lanRes.data.accessToken
                settingsStore.saveLoginSession(email = "LAN Access", response = lanRes.data)
                LanConnectOutcome.Connected(health, lanRes.data)
            }
            is ApiResult.NetworkError -> {
                LanConnectOutcome.LanAccessFailed(health, 0, TIMEOUT_MESSAGE)
            }
            ApiResult.NotFound -> {
                LanConnectOutcome.LanAccessFailed(
                    health,
                    404,
                    "LAN auto-access endpoint returned 404. Use Advanced sign-in if counter PC is not in Development mode."
                )
            }
            is ApiResult.Unauthorized -> {
                LanConnectOutcome.LanAccessFailed(health, 401, lanRes.message)
            }
            is ApiResult.HttpError -> {
                LanConnectOutcome.LanAccessFailed(health, lanRes.code, lanRes.message)
            }
        }
    }

    /**
     * Silent renewal attempt on 401 using passwordless POST /api/v1/auth/lan-access.
     */
    suspend fun tryRefreshLanToken(): Boolean = withContext(Dispatchers.IO) {
        val cloudUrl = ApiClientFactory.normalizeBaseUrl(getSessionSnapshot().cloudBaseUrl)
        if (ApiClientFactory.validateServerUrl(cloudUrl) != null) return@withContext false
        val cloudApi = ApiClientFactory.createCloudAuthApi(cloudUrl)
        when (val lanRes = safeCall { cloudApi.lanAccess() }) {
            is ApiResult.Success -> {
                cachedToken = lanRes.data.accessToken
                settingsStore.saveLoginSession(email = "LAN Access", response = lanRes.data)
                true
            }
            else -> false
        }
    }

    /** Optional Advanced fallback only if lan-access returns 404 or fails. */
    suspend fun loginFallback(
        email: String,
        password: String
    ): ApiResult<LoginResponse> = withContext(Dispatchers.IO) {
        val snap = getSessionSnapshot()
        val cloudUrl = ApiClientFactory.normalizeBaseUrl(snap.cloudBaseUrl)
        val validationError = ApiClientFactory.validateServerUrl(cloudUrl)
        if (validationError != null) {
            return@withContext ApiResult.HttpError(0, "Cloud API URL invalid: $validationError")
        }
        val api = ApiClientFactory.createCloudAuthApi(cloudUrl)
        val result = safeCall(isLoginCall = true) {
            api.login(LoginRequest(email = email.trim(), password = password))
        }
        if (result is ApiResult.Success) {
            cachedToken = result.data.accessToken
            settingsStore.saveLoginSession(email, result.data)
        }
        result
    }

    suspend fun fetchTables(): ApiResult<List<TableSummaryDto>> = withContext(Dispatchers.IO) {
        val api = getBranchApi() ?: return@withContext ApiResult.HttpError(0, "Branch API URL is not configured.")
        when (val result = safeCall { api.getTables() }) {
            is ApiResult.Success -> {
                val byNumber = result.data.associateBy { it.tableNumber }
                val normalized = VALID_TABLES.map { number ->
                    byNumber[number] ?: TableSummaryDto(tableNumber = number)
                }
                ApiResult.Success(normalized)
            }
            else -> result
        }
    }

    suspend fun fetchTableOrder(tableNumber: Int): ApiResult<TableOrderDto?> = withContext(Dispatchers.IO) {
        if (tableNumber !in VALID_TABLES) {
            return@withContext ApiResult.HttpError(400, "Only tables 1–8 are supported.")
        }
        val api = getBranchApi() ?: return@withContext ApiResult.HttpError(0, "Branch API URL is not configured.")
        when (val result = safeCall { api.getTableOrder(tableNumber) }) {
            is ApiResult.Success -> ApiResult.Success(result.data)
            ApiResult.NotFound -> ApiResult.Success(null)
            is ApiResult.HttpError -> result
            is ApiResult.NetworkError -> result
            is ApiResult.Unauthorized -> result
        }
    }

    /**
     * Saves cart line to table using PUT /api/v1/dining/tables/{n}/order (merge = true).
     * If Branch API is unreachable or older pending lines exist, queues locally in Room
     * and automatically syncs once connection is re-established.
     */
    suspend fun addLineOrQueueOffline(
        tableNumber: Int,
        product: ProductDto,
        quantity: Int,
        notes: String?
    ): AddLineOutcome = withContext(Dispatchers.IO) {
        if (tableNumber !in VALID_TABLES) {
            return@withContext AddLineOutcome.Failed("Only tables 1–8 are supported.")
        }
        val cleanQty = quantity.coerceAtLeast(1)
        val cleanedNotes = notes?.trim()?.takeIf { it.isNotEmpty() }

        val existingPending = waiterDao.getAllPendingLinesOnce()
            .filter { it.status == QueueStatus.PENDING }
        if (existingPending.isNotEmpty()) {
            val flush = syncPendingQueue(includeFailed = false)
            if (flush.hitUnauthorized) {
                return@withContext AddLineOutcome.Unauthorized(SESSION_EXPIRED_MESSAGE)
            }
            if (flush.hitNetworkError || waiterDao.getAllPendingLinesOnce().any { it.status == QueueStatus.PENDING }) {
                val queued = enqueueLine(tableNumber, product, cleanQty, cleanedNotes)
                return@withContext AddLineOutcome.QueuedOffline(queued)
            }
        }

        val api = getBranchApi()
        if (api == null) {
            val queued = enqueueLine(tableNumber, product, cleanQty, cleanedNotes)
            return@withContext AddLineOutcome.QueuedOffline(queued)
        }

        val putRequest = UpdateOrderRequest(
            lines = listOf(
                UpdateOrderLineRequest(
                    productId = product.id,
                    productName = product.name,
                    unitPrice = product.effectivePrice,
                    quantity = cleanQty,
                    notes = cleanedNotes
                )
            ),
            merge = true
        )

        when (val res = safeCallNullable { api.updateTableOrder(tableNumber, putRequest) }) {
            is ApiResult.Success -> AddLineOutcome.Synced(res.data)
            is ApiResult.NetworkError -> {
                val queued = enqueueLine(tableNumber, product, cleanQty, cleanedNotes)
                AddLineOutcome.QueuedOffline(queued)
            }
            is ApiResult.Unauthorized -> AddLineOutcome.Unauthorized(res.message)
            is ApiResult.HttpError -> AddLineOutcome.Failed(res.message)
            ApiResult.NotFound -> AddLineOutcome.Failed("Table order endpoint returned 404.")
        }
    }

    suspend fun sendKot(tableNumber: Int): ApiResult<Unit> = withContext(Dispatchers.IO) {
        if (tableNumber !in VALID_TABLES) {
            return@withContext ApiResult.HttpError(400, "Only tables 1–8 are supported.")
        }
        val api = getBranchApi() ?: return@withContext ApiResult.HttpError(0, "Branch API URL is not configured.")
        when (val res = safeCallNullable { api.sendKot(tableNumber) }) {
            is ApiResult.Success -> ApiResult.Success(Unit)
            is ApiResult.NetworkError -> res
            is ApiResult.Unauthorized -> res
            is ApiResult.HttpError -> res
            ApiResult.NotFound -> ApiResult.HttpError(404, "No open order found for Table $tableNumber.")
        }
    }

    suspend fun replaceSyncedOrderLines(
        tableNumber: Int,
        lines: List<OrderLineDto>
    ): ApiResult<TableOrderDto?> = withContext(Dispatchers.IO) {
        if (tableNumber !in VALID_TABLES) {
            return@withContext ApiResult.HttpError(400, "Only tables 1–8 are supported.")
        }
        if (lines.isEmpty()) {
            return@withContext when (val cleared = clearTableOrder(tableNumber)) {
                is ApiResult.Success -> ApiResult.Success(null)
                is ApiResult.NetworkError -> cleared
                is ApiResult.Unauthorized -> cleared
                is ApiResult.HttpError -> cleared
                ApiResult.NotFound -> ApiResult.Success(null)
            }
        }

        val api = getBranchApi() ?: return@withContext ApiResult.HttpError(0, "Branch API URL is not configured.")
        val putRequest = UpdateOrderRequest(
            lines = lines.map { line ->
                UpdateOrderLineRequest(
                    productId = line.productId,
                    productName = line.productName,
                    unitPrice = line.unitPrice,
                    quantity = line.quantity,
                    notes = line.notes
                )
            },
            merge = false
        )
        when (val res = safeCallNullable { api.updateTableOrder(tableNumber, putRequest) }) {
            is ApiResult.Success -> ApiResult.Success(res.data)
            is ApiResult.NetworkError -> res
            is ApiResult.Unauthorized -> res
            is ApiResult.HttpError -> res
            ApiResult.NotFound -> ApiResult.HttpError(404, "Table order not found.")
        }
    }

    suspend fun removeSyncedOrderLine(
        tableNumber: Int,
        line: OrderLineDto
    ): ApiResult<TableOrderDto?> = withContext(Dispatchers.IO) {
        when (val current = fetchTableOrder(tableNumber)) {
            is ApiResult.Success -> {
                val order = current.data
                    ?: return@withContext ApiResult.HttpError(404, "No open order on this table.")
                val remaining = order.lines.filterNot { linesEquivalent(it, line) }
                replaceSyncedOrderLines(tableNumber, remaining)
            }
            is ApiResult.HttpError -> current
            is ApiResult.NetworkError -> current
            is ApiResult.Unauthorized -> current
            ApiResult.NotFound -> ApiResult.HttpError(404, "No open order on this table.")
        }
    }

    suspend fun decreaseSyncedOrderLineQuantity(
        tableNumber: Int,
        line: OrderLineDto
    ): ApiResult<TableOrderDto?> = withContext(Dispatchers.IO) {
        when (val current = fetchTableOrder(tableNumber)) {
            is ApiResult.Success -> {
                val order = current.data
                    ?: return@withContext ApiResult.HttpError(404, "No open order on this table.")
                val updated = order.lines.mapNotNull { existing ->
                    if (!linesEquivalent(existing, line)) {
                        existing
                    } else if (existing.quantity <= 1) {
                        null
                    } else {
                        existing.copy(quantity = existing.quantity - 1)
                    }
                }
                replaceSyncedOrderLines(tableNumber, updated)
            }
            is ApiResult.HttpError -> current
            is ApiResult.NetworkError -> current
            is ApiResult.Unauthorized -> current
            ApiResult.NotFound -> ApiResult.HttpError(404, "No open order on this table.")
        }
    }

    private fun linesEquivalent(left: OrderLineDto, right: OrderLineDto): Boolean =
        left.productId == right.productId
            && (left.notes ?: "").trim() == (right.notes ?: "").trim()

    suspend fun clearTableOrder(tableNumber: Int): ApiResult<Unit> = withContext(Dispatchers.IO) {
        if (tableNumber !in VALID_TABLES) {
            return@withContext ApiResult.HttpError(400, "Only tables 1–8 are supported.")
        }
        val api = getBranchApi() ?: return@withContext ApiResult.HttpError(0, "Branch API URL is not configured.")
        when (val res = safeCallNullable { api.clearTableOrder(tableNumber) }) {
            is ApiResult.Success -> ApiResult.Success(Unit)
            ApiResult.NotFound -> ApiResult.Success(Unit)
            is ApiResult.NetworkError -> res
            is ApiResult.Unauthorized -> res
            is ApiResult.HttpError -> res
        }
    }

    private suspend fun enqueueLine(
        tableNumber: Int,
        product: ProductDto,
        quantity: Int,
        notes: String?
    ): PendingOrderLineEntity {
        val draft = PendingOrderLineEntity(
            tableNumber = tableNumber,
            productId = product.id,
            productName = product.name,
            unitPrice = product.effectivePrice,
            quantity = quantity,
            notes = notes,
            status = QueueStatus.PENDING,
            createdAtMillis = System.currentTimeMillis()
        )
        val id = waiterDao.insertPendingLine(draft)
        return draft.copy(localId = id)
    }

    /**
     * Flushes queued PUT /api/v1/dining/tables/{n}/order (merge=true) items in FIFO order.
     */
    suspend fun syncPendingQueue(includeFailed: Boolean = false): QueueSyncSummary =
        withContext(Dispatchers.IO) {
            if (!syncMutex.tryLock()) {
                return@withContext QueueSyncSummary(
                    remainingCount = waiterDao.getAllPendingLinesOnce().size
                )
            }
            try {
                val session = getSessionSnapshot()
                if (!session.hasUrls || !session.isLoggedIn) {
                    return@withContext QueueSyncSummary(
                        remainingCount = waiterDao.getAllPendingLinesOnce().size
                    )
                }
                val api = getBranchApi() ?: return@withContext QueueSyncSummary(
                    remainingCount = waiterDao.getAllPendingLinesOnce().size,
                    hitNetworkError = true
                )

                if (includeFailed) {
                    waiterDao.resetFailedToPending()
                }

                val queue = waiterDao.getAllPendingLinesOnce()
                if (queue.isEmpty()) return@withContext QueueSyncSummary()

                var synced = 0
                var failed = 0
                var hitNetwork = false
                var hitUnauthorized = false

                for (item in queue) {
                    if (item.status == QueueStatus.FAILED && !includeFailed) {
                        continue
                    }
                    waiterDao.updatePendingLine(item.copy(status = QueueStatus.SYNCING, lastError = null))

                    val req = UpdateOrderRequest(
                        lines = listOf(
                            UpdateOrderLineRequest(
                                productId = item.productId,
                                productName = item.productName,
                                unitPrice = item.unitPrice,
                                quantity = item.quantity,
                                notes = item.notes
                            )
                        ),
                        merge = true
                    )

                    when (val res = safeCallNullable { api.updateTableOrder(item.tableNumber, req) }) {
                        is ApiResult.Success -> {
                            waiterDao.deletePendingLineById(item.localId)
                            synced++
                        }
                        is ApiResult.NetworkError -> {
                            waiterDao.updatePendingLine(
                                item.copy(
                                    status = QueueStatus.PENDING,
                                    retryCount = item.retryCount + 1,
                                    lastError = BRANCH_OFFLINE_MESSAGE
                                )
                            )
                            hitNetwork = true
                            break
                        }
                        is ApiResult.Unauthorized -> {
                            waiterDao.updatePendingLine(
                                item.copy(
                                    status = QueueStatus.PENDING,
                                    lastError = SESSION_EXPIRED_MESSAGE
                                )
                            )
                            hitUnauthorized = true
                            break
                        }
                        is ApiResult.HttpError -> {
                            waiterDao.updatePendingLine(
                                item.copy(
                                    status = QueueStatus.FAILED,
                                    retryCount = item.retryCount + 1,
                                    lastError = res.message
                                )
                            )
                            failed++
                        }
                        ApiResult.NotFound -> {
                            waiterDao.updatePendingLine(
                                item.copy(
                                    status = QueueStatus.FAILED,
                                    retryCount = item.retryCount + 1,
                                    lastError = "Table or item endpoint returned 404."
                                )
                            )
                            failed++
                        }
                    }
                }

                QueueSyncSummary(
                    syncedCount = synced,
                    failedCount = failed,
                    remainingCount = waiterDao.getAllPendingLinesOnce().size,
                    hitNetworkError = hitNetwork,
                    hitUnauthorized = hitUnauthorized
                )
            } finally {
                syncMutex.unlock()
            }
        }

    suspend fun retryPendingLine(localId: Long): QueueSyncSummary = withContext(Dispatchers.IO) {
        val row = waiterDao.getPendingLineById(localId) ?: return@withContext QueueSyncSummary(
            remainingCount = waiterDao.getAllPendingLinesOnce().size
        )
        waiterDao.updatePendingLine(row.copy(status = QueueStatus.PENDING, lastError = null))
        syncPendingQueue(includeFailed = false)
    }

    suspend fun discardPendingLine(localId: Long) = withContext(Dispatchers.IO) {
        waiterDao.deletePendingLineById(localId)
    }

    suspend fun refreshCatalogIntoCache(): ApiResult<Pair<List<CategoryDto>, List<ProductDto>>> =
        withContext(Dispatchers.IO) {
            val snap = getSessionSnapshot()
            if (!snap.isLoggedIn) {
                return@withContext ApiResult.Unauthorized(SESSION_EXPIRED_MESSAGE)
            }

            when (val cloud = fetchCatalogBundleFromCloud()) {
                is ApiResult.Success -> if (cloud.data.second.isNotEmpty()) {
                    cacheCatalogBundle(cloud.data)
                    return@withContext cloud
                } else {
                    // fall through to branch
                }
                is ApiResult.Unauthorized -> return@withContext cloud
                is ApiResult.NetworkError -> { /* try branch */ }
                else -> { /* try branch */ }
            }

            val branchApi = getBranchApi()
                ?: return@withContext ApiResult.HttpError(0, "Branch API URL is not configured.")
            when (val branch = fetchCatalogBundleFromBranch(branchApi)) {
                is ApiResult.Success -> {
                    if (branch.data.second.isEmpty()) {
                        ApiResult.HttpError(
                            0,
                            "Menu empty — keep desktop POS running; menu is synced from Cloud API (:5031)."
                        )
                    } else {
                        cacheCatalogBundle(branch.data)
                        branch
                    }
                }
                else -> branch
            }
        }

    private suspend fun fetchCatalogBundleFromCloud(): ApiResult<Pair<List<CategoryDto>, List<ProductDto>>> {
        val snap = getSessionSnapshot()
        val cloudUrl = ApiClientFactory.normalizeBaseUrl(snap.cloudBaseUrl)
        if (ApiClientFactory.validateServerUrl(cloudUrl) != null) {
            return ApiResult.HttpError(0, "Cloud API URL is not configured.")
        }
        val api = ApiClientFactory.createCloudCatalogApi(cloudUrl) { cachedToken.ifBlank { snap.accessToken } }
        return fetchCatalogBundle(api::getCategories, api::getProducts)
    }

    private suspend fun fetchCatalogBundleFromBranch(
        api: BranchApi
    ): ApiResult<Pair<List<CategoryDto>, List<ProductDto>>> =
        fetchCatalogBundle(api::getCategories, api::getProducts)

    private suspend fun fetchCatalogBundle(
        categoriesCall: suspend () -> Response<List<CategoryDto>>,
        productsCall: suspend () -> Response<List<ProductDto>>
    ): ApiResult<Pair<List<CategoryDto>, List<ProductDto>>> {
        val categoriesRes = safeCall { categoriesCall() }
        if (categoriesRes is ApiResult.Unauthorized) return categoriesRes
        if (categoriesRes is ApiResult.NetworkError) return categoriesRes

        val productsRes = safeCall { productsCall() }
        return when (productsRes) {
            is ApiResult.Success -> {
                val categories = if (categoriesRes is ApiResult.Success) {
                    categoriesRes.data
                        .filter { it.isActive != false }
                        .sortedWith(compareBy({ it.resolvedSortOrder() }, { it.name.lowercase() }))
                } else {
                    emptyList()
                }
                val activeCategoryIds = categories.map { it.id }.toSet()
                val categoryNames = categories.associate { it.id to it.name }
                val products = productsRes.data
                    .filter { it.isOrderable && it.categoryId != null && activeCategoryIds.contains(it.categoryId) }
                    .map { product ->
                        if (product.categoryName.isNullOrBlank() && product.categoryId != null) {
                            product.copy(categoryName = categoryNames[product.categoryId])
                        } else {
                            product
                        }
                    }
                    .sortedBy { it.name.lowercase() }

                ApiResult.Success(categories to products)
            }
            is ApiResult.NotFound -> ApiResult.HttpError(404, "Products endpoint not found.")
            is ApiResult.Unauthorized -> productsRes
            is ApiResult.NetworkError -> productsRes
            is ApiResult.HttpError -> productsRes
        }
    }

    private suspend fun cacheCatalogBundle(bundle: Pair<List<CategoryDto>, List<ProductDto>>) {
        val now = System.currentTimeMillis()
        val (categories, products) = bundle
        waiterDao.replaceCatalog(
            categories = categories.map { it.toEntity(now) },
            products = products.map { it.toEntity(now) }
        )
    }

    private suspend fun <T> safeCall(
        isLoginCall: Boolean = false,
        block: suspend () -> Response<T>
    ): ApiResult<T> {
        return try {
            val response = block()
            if (response.isSuccessful) {
                val body = response.body()
                if (body != null) {
                    ApiResult.Success(body)
                } else {
                    ApiResult.HttpError(response.code(), "Empty response from server.")
                }
            } else {
                mapErrorResponse(response.code(), response.errorBody()?.string(), isLoginCall)
            }
        } catch (e: CancellationException) {
            throw e
        } catch (_: SocketTimeoutException) {
            ApiResult.NetworkError(TIMEOUT_MESSAGE, isTimeout = true)
        } catch (_: ConnectException) {
            ApiResult.NetworkError(TIMEOUT_MESSAGE, isTimeout = true)
        } catch (_: UnknownHostException) {
            ApiResult.NetworkError(TIMEOUT_MESSAGE, isTimeout = true)
        } catch (_: IOException) {
            ApiResult.NetworkError(TIMEOUT_MESSAGE, isTimeout = true)
        } catch (_: Exception) {
            ApiResult.HttpError(0, "Unexpected response from server.")
        }
    }

    private suspend fun <T> safeCallNullable(
        block: suspend () -> Response<T>
    ): ApiResult<T?> {
        return try {
            val response = block()
            if (response.isSuccessful) {
                ApiResult.Success(response.body())
            } else {
                mapErrorResponse(response.code(), response.errorBody()?.string(), isLoginCall = false)
            }
        } catch (e: CancellationException) {
            throw e
        } catch (_: SocketTimeoutException) {
            ApiResult.NetworkError(TIMEOUT_MESSAGE, isTimeout = true)
        } catch (_: ConnectException) {
            ApiResult.NetworkError(TIMEOUT_MESSAGE, isTimeout = true)
        } catch (_: UnknownHostException) {
            ApiResult.NetworkError(TIMEOUT_MESSAGE, isTimeout = true)
        } catch (_: IOException) {
            ApiResult.NetworkError(TIMEOUT_MESSAGE, isTimeout = true)
        } catch (_: Exception) {
            ApiResult.HttpError(0, "Unexpected response from server.")
        }
    }

    private fun mapErrorResponse(code: Int, rawErrorBody: String?, isLoginCall: Boolean): ApiResult<Nothing> {
        val serverMessage = parseErrorMessage(rawErrorBody)
        return when (code) {
            401 -> ApiResult.Unauthorized(
                if (isLoginCall) {
                    serverMessage ?: "Invalid email or password."
                } else {
                    SESSION_EXPIRED_MESSAGE
                }
            )
            403 -> ApiResult.HttpError(403, serverMessage ?: "You do not have permission for this action.")
            404 -> ApiResult.NotFound
            else -> ApiResult.HttpError(
                code,
                serverMessage ?: "Server returned error $code."
            )
        }
    }

    private fun parseErrorMessage(raw: String?): String? {
        if (raw.isNullOrBlank()) return null
        return runCatching {
            val json = JSONObject(raw)
            json.optString("message").takeIf { it.isNotBlank() }
                ?: json.optString("error").takeIf { it.isNotBlank() }
                ?: json.optString("title").takeIf { it.isNotBlank() }
        }.getOrNull() ?: raw.take(140).trim().takeIf { !it.startsWith("<") }
    }
}
