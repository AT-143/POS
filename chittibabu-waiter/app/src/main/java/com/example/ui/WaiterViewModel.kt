package com.example.ui

import android.app.Application
import android.content.Context
import android.net.ConnectivityManager
import android.net.Network
import android.net.NetworkCapabilities
import android.net.NetworkRequest
import androidx.lifecycle.AndroidViewModel
import androidx.lifecycle.viewModelScope
import com.example.data.local.PendingOrderLineEntity
import com.example.data.local.WaiterDatabase
import com.example.data.model.ApiResult
import com.example.data.model.CategoryDto
import com.example.data.model.ProductDto
import com.example.data.model.OrderLineDto
import com.example.data.model.WaiterPairingJson
import com.example.data.model.TableOrderDto
import com.example.data.model.TableSummaryDto
import com.example.data.remote.ApiClientFactory
import com.example.data.repository.AddLineOutcome
import com.example.data.repository.DualHealthResult
import com.example.data.repository.LanConnectOutcome
import com.example.data.repository.WaiterRepository
import com.example.data.store.SessionConfig
import com.example.data.store.SettingsStore
import kotlinx.coroutines.Job
import kotlinx.coroutines.delay
import kotlinx.coroutines.flow.MutableStateFlow
import kotlinx.coroutines.flow.SharingStarted
import kotlinx.coroutines.flow.StateFlow
import kotlinx.coroutines.flow.asStateFlow
import kotlinx.coroutines.flow.combine
import kotlinx.coroutines.flow.first
import kotlinx.coroutines.flow.stateIn
import kotlinx.coroutines.flow.update
import kotlinx.coroutines.isActive
import kotlinx.coroutines.launch

enum class ConnectionState {
    CHECKING,
    CONNECTED,
    OFFLINE
}

enum class StartupDestination {
    CHECKING,
    TABLES,
    CONNECT,
    QR_PAIR
}

data class ConnectUiState(
    val isChecking: Boolean = false,
    val health: DualHealthResult? = null,
    val errorMessage: String? = null,
    val lanAccessFailed: Boolean = false,
    val isFallbackLoggingIn: Boolean = false,
    val fallbackError: String? = null
)

data class TablesUiState(
    val tables: List<TableSummaryDto> = WaiterRepository.VALID_TABLES.map { TableSummaryDto(it) },
    val isLoading: Boolean = false,
    val isRefreshing: Boolean = false,
    val errorMessage: String? = null,
    val lastSyncedMillis: Long? = null
)

data class TableDetailUiState(
    val tableNumber: Int = 1,
    val order: TableOrderDto? = null,
    val isLoading: Boolean = false,
    val isRefreshing: Boolean = false,
    val isSendingKot: Boolean = false,
    val isClearingTable: Boolean = false,
    val isUpdatingLines: Boolean = false,
    val errorMessage: String? = null,
    val lastSyncedMillis: Long? = null
)

data class MenuUiState(
    val categories: List<CategoryDto> = emptyList(),
    val products: List<ProductDto> = emptyList(),
    val lastCatalogSyncMillis: Long? = null,
    val isLoading: Boolean = false,
    val isRefreshing: Boolean = false,
    val isSubmitting: Boolean = false,
    val isUsingCachedMenuOffline: Boolean = false,
    val errorMessage: String? = null,
    val selectedCategoryId: String? = null,
    val searchQuery: String = "",
    val addedCountThisVisit: Int = 0
)

class WaiterViewModel(application: Application) : AndroidViewModel(application) {
    private val settingsStore = SettingsStore(application.applicationContext)
    private val waiterDao = WaiterDatabase.getInstance(application.applicationContext).waiterDao()
    val repository = WaiterRepository(settingsStore, waiterDao)

    private val _startupDestination = MutableStateFlow(StartupDestination.CHECKING)
    val startupDestination: StateFlow<StartupDestination> = _startupDestination.asStateFlow()

    private val _session = MutableStateFlow(SessionConfig())
    val session: StateFlow<SessionConfig> = _session.asStateFlow()

    private val _connectionState = MutableStateFlow(ConnectionState.CHECKING)
    val connectionState: StateFlow<ConnectionState> = _connectionState.asStateFlow()

    private val _connectState = MutableStateFlow(ConnectUiState())
    val connectState: StateFlow<ConnectUiState> = _connectState.asStateFlow()

    private val _tablesState = MutableStateFlow(TablesUiState())
    val tablesState: StateFlow<TablesUiState> = _tablesState.asStateFlow()

    private val _tableDetailState = MutableStateFlow(TableDetailUiState())
    val tableDetailState: StateFlow<TableDetailUiState> = _tableDetailState.asStateFlow()

    private val _menuTransient = MutableStateFlow(MenuUiState())

    val menuState: StateFlow<MenuUiState> = combine(
        repository.cachedCategoriesFlow,
        repository.cachedProductsFlow,
        repository.lastCatalogSyncMillisFlow,
        _menuTransient
    ) { cachedCats, cachedProds, lastSync, ui ->
        ui.copy(
            categories = cachedCats,
            products = cachedProds,
            lastCatalogSyncMillis = lastSync,
            isLoading = ui.isLoading && cachedProds.isEmpty()
        )
    }.stateIn(
        scope = viewModelScope,
        started = SharingStarted.WhileSubscribed(5_000L),
        initialValue = MenuUiState()
    )

    val pendingLines: StateFlow<List<PendingOrderLineEntity>> = repository.pendingLinesFlow
        .stateIn(
            scope = viewModelScope,
            started = SharingStarted.WhileSubscribed(5_000L),
            initialValue = emptyList()
        )

    private val _isSyncingQueue = MutableStateFlow(false)
    val isSyncingQueue: StateFlow<Boolean> = _isSyncingQueue.asStateFlow()

    private val _authFallbackRequired = MutableStateFlow(false)
    val authFallbackRequired: StateFlow<Boolean> = _authFallbackRequired.asStateFlow()

    private val _snackbarMessage = MutableStateFlow<String?>(null)
    val snackbarMessage: StateFlow<String?> = _snackbarMessage.asStateFlow()

    private var pollingJob: Job? = null
    private var connectivityManager: ConnectivityManager? = null
    private var networkCallback: ConnectivityManager.NetworkCallback? = null

    init {
        viewModelScope.launch {
            repository.recoverStuckQueueItems()
            launch {
                repository.sessionFlow.collect { config ->
                    _session.value = config
                }
            }
            settingsStore.migrateLegacyPairingIfNeeded()
            val initial = repository.sessionFlow.first()
            _session.value = initial
            if (!initial.isCounterPaired || !initial.hasUrls) {
                _startupDestination.value = StartupDestination.QR_PAIR
                _connectionState.value = ConnectionState.OFFLINE
                return@launch
            }
            performStartupConnect(initial.branchBaseUrl, initial.cloudBaseUrl)
        }
        registerNetworkCallback(application.applicationContext)
    }

    private fun registerNetworkCallback(context: Context) {
        val cm = context.getSystemService(Context.CONNECTIVITY_SERVICE) as? ConnectivityManager ?: return
        connectivityManager = cm
        val wifiRequest = NetworkRequest.Builder()
            .addTransportType(NetworkCapabilities.TRANSPORT_WIFI)
            .build()
        val fallbackRequest = NetworkRequest.Builder()
            .addCapability(NetworkCapabilities.NET_CAPABILITY_INTERNET)
            .build()
        val callback = object : ConnectivityManager.NetworkCallback() {
            override fun onAvailable(network: Network) {
                val snap = _session.value
                if (snap.hasUrls && snap.isLoggedIn) {
                    viewModelScope.launch {
                        delay(800L)
                        syncPendingQueue(manual = false)
                        val health = repository.checkBothHealth(snap.branchBaseUrl, snap.cloudBaseUrl)
                        _connectionState.value = if (health.bothHealthy) {
                            ConnectionState.CONNECTED
                        } else {
                            ConnectionState.OFFLINE
                        }
                    }
                }
            }
        }
        networkCallback = callback
        runCatching { cm.registerNetworkCallback(wifiRequest, callback) }
            .onFailure { runCatching { cm.registerNetworkCallback(fallbackRequest, callback) } }
    }

    override fun onCleared() {
        super.onCleared()
        stopTablesPolling()
        val cm = connectivityManager
        val cb = networkCallback
        if (cm != null && cb != null) {
            runCatching { cm.unregisterNetworkCallback(cb) }
        }
    }

    fun clearSnackbar() {
        _snackbarMessage.value = null
    }

    fun clearFallbackError() {
        _connectState.update { it.copy(fallbackError = null) }
    }

    fun dismissAuthFallbackDialog() {
        _authFallbackRequired.value = false
    }

    fun applyQrPairingPayload(raw: String) {
        val payload = WaiterPairingJson.parse(raw)
        if (payload == null) {
            _connectState.update {
                it.copy(errorMessage = "Invalid QR — use the code on counter POS → Waiters.")
            }
            return
        }
        val branchErr = ApiClientFactory.validateServerUrl(payload.branchUrl)
        if (branchErr != null) {
            _connectState.update { it.copy(errorMessage = "QR branch URL: $branchErr") }
            return
        }
        val cloudErr = ApiClientFactory.validateServerUrl(payload.cloudUrl)
        if (cloudErr != null) {
            _connectState.update { it.copy(errorMessage = "QR cloud URL: $cloudErr") }
            return
        }
        viewModelScope.launch {
            repository.saveServerUrls(payload.branchUrl, payload.cloudUrl)
            _connectState.update { it.copy(isChecking = true, errorMessage = null) }
            performStartupConnect(payload.branchUrl, payload.cloudUrl)
        }
    }

    /**
     * Startup check: GET both Branch /health and Cloud /health.
     * If BOTH pass, POST {CloudUrl}/api/v1/auth/lan-access with empty body
     * and go straight to the main waiter Tables screen.
     */
    private suspend fun performStartupConnect(branchUrl: String, cloudUrl: String) {
        _connectionState.value = ConnectionState.CHECKING
        _connectState.update { it.copy(isChecking = true, errorMessage = null, lanAccessFailed = false) }
        when (val outcome = repository.connectWithLanAccess(branchUrl, cloudUrl)) {
            is LanConnectOutcome.Connected -> {
                _connectionState.value = ConnectionState.CONNECTED
                _connectState.value = ConnectUiState(health = outcome.health)
                _authFallbackRequired.value = false
                _startupDestination.value = StartupDestination.TABLES
                syncPendingQueue(manual = false)
                openMenuForTable(forceRefresh = true)
            }
            is LanConnectOutcome.HealthFailed -> {
                _connectionState.value = ConnectionState.OFFLINE
                _connectState.value = ConnectUiState(
                    isChecking = false,
                    health = outcome.health,
                    errorMessage = outcome.health.summaryError,
                    lanAccessFailed = false
                )
                _startupDestination.value = StartupDestination.CONNECT
            }
            is LanConnectOutcome.LanAccessFailed -> {
                _connectionState.value = if (outcome.health.bothHealthy) {
                    ConnectionState.CONNECTED
                } else {
                    ConnectionState.OFFLINE
                }
                _connectState.value = ConnectUiState(
                    isChecking = false,
                    health = outcome.health,
                    errorMessage = outcome.message,
                    lanAccessFailed = true
                )
                _startupDestination.value = StartupDestination.CONNECT
            }
        }
    }

    fun saveAndConnect(
        branchUrl: String,
        cloudUrl: String,
        onConnected: () -> Unit = {}
    ) {
        val branchErr = ApiClientFactory.validateServerUrl(branchUrl)
        if (branchErr != null) {
            _connectState.update { it.copy(errorMessage = "Branch URL: $branchErr") }
            return
        }
        val cloudErr = ApiClientFactory.validateServerUrl(cloudUrl)
        if (cloudErr != null) {
            _connectState.update { it.copy(errorMessage = "Cloud URL: $cloudErr") }
            return
        }
        viewModelScope.launch {
            repository.saveServerUrls(branchUrl, cloudUrl)
            _connectionState.value = ConnectionState.CHECKING
            _connectState.update {
                it.copy(isChecking = true, errorMessage = null, lanAccessFailed = false, fallbackError = null)
            }
            when (val outcome = repository.connectWithLanAccess(branchUrl, cloudUrl)) {
                is LanConnectOutcome.Connected -> {
                    _connectionState.value = ConnectionState.CONNECTED
                    _connectState.value = ConnectUiState(health = outcome.health)
                    _authFallbackRequired.value = false
                    _startupDestination.value = StartupDestination.TABLES
                    _snackbarMessage.value = "Connected to counter PC"
                    syncPendingQueue(manual = false)
                    onConnected()
                }
                is LanConnectOutcome.HealthFailed -> {
                    _connectionState.value = ConnectionState.OFFLINE
                    _connectState.update {
                        it.copy(
                            isChecking = false,
                            health = outcome.health,
                            errorMessage = outcome.health.summaryError,
                            lanAccessFailed = false
                        )
                    }
                }
                is LanConnectOutcome.LanAccessFailed -> {
                    _connectionState.value = if (outcome.health.bothHealthy) {
                        ConnectionState.CONNECTED
                    } else {
                        ConnectionState.OFFLINE
                    }
                    _connectState.update {
                        it.copy(
                            isChecking = false,
                            health = outcome.health,
                            errorMessage = outcome.message,
                            lanAccessFailed = true
                        )
                    }
                }
            }
        }
    }

    fun saveUrlsOnly(branchUrl: String, cloudUrl: String, onSaved: () -> Unit) {
        val branchErr = ApiClientFactory.validateServerUrl(branchUrl)
        if (branchErr != null) {
            _connectState.update { it.copy(errorMessage = "Branch URL: $branchErr") }
            return
        }
        val cloudErr = ApiClientFactory.validateServerUrl(cloudUrl)
        if (cloudErr != null) {
            _connectState.update { it.copy(errorMessage = "Cloud URL: $cloudErr") }
            return
        }
        viewModelScope.launch {
            repository.saveServerUrls(branchUrl, cloudUrl)
            onSaved()
        }
    }

    /** Optional Advanced fallback login only if lan-access returns 404 or fails. */
    fun loginFallback(
        branchUrl: String,
        cloudUrl: String,
        email: String,
        password: String,
        onSuccess: () -> Unit
    ) {
        if (email.isBlank() || password.isBlank()) {
            _connectState.update { it.copy(fallbackError = "Enter both email and password.") }
            return
        }
        val branchErr = ApiClientFactory.validateServerUrl(branchUrl)
        val cloudErr = ApiClientFactory.validateServerUrl(cloudUrl)
        if (branchErr != null || cloudErr != null) {
            _connectState.update { it.copy(fallbackError = branchErr ?: cloudErr) }
            return
        }
        viewModelScope.launch {
            repository.saveServerUrls(branchUrl, cloudUrl)
            _connectState.update { it.copy(isFallbackLoggingIn = true, fallbackError = null) }
            when (val res = repository.loginFallback(email, password)) {
                is ApiResult.Success -> {
                    val health = repository.checkBothHealth(branchUrl, cloudUrl)
                    _connectionState.value = if (health.branchHealthy) {
                        ConnectionState.CONNECTED
                    } else {
                        ConnectionState.OFFLINE
                    }
                    _connectState.value = ConnectUiState(health = health)
                    _authFallbackRequired.value = false
                    _startupDestination.value = StartupDestination.TABLES
                    syncPendingQueue(manual = false)
                    onSuccess()
                }
                is ApiResult.Unauthorized -> _connectState.update {
                    it.copy(isFallbackLoggingIn = false, fallbackError = res.message)
                }
                is ApiResult.NetworkError -> _connectState.update {
                    it.copy(isFallbackLoggingIn = false, fallbackError = res.message)
                }
                is ApiResult.HttpError -> _connectState.update {
                    it.copy(isFallbackLoggingIn = false, fallbackError = res.message)
                }
                ApiResult.NotFound -> _connectState.update {
                    it.copy(
                        isFallbackLoggingIn = false,
                        fallbackError = "Login endpoint (/api/v1/auth/login) not found on Cloud API."
                    )
                }
            }
        }
    }

    private suspend fun handleUnauthorized(): Boolean {
        val refreshed = repository.tryRefreshLanToken()
        if (!refreshed) {
            _authFallbackRequired.value = true
        }
        return refreshed
    }

    fun startTablesPolling() {
        if (pollingJob?.isActive == true) return
        pollingJob = viewModelScope.launch {
            refreshTables(isInitial = _tablesState.value.lastSyncedMillis == null, isManual = false)
            while (isActive) {
                delay(5_000L)
                refreshTables(isInitial = false, isManual = false)
            }
        }
    }

    fun stopTablesPolling() {
        pollingJob?.cancel()
        pollingJob = null
    }

    fun refreshTables(isInitial: Boolean = false, isManual: Boolean = true) {
        viewModelScope.launch {
            _tablesState.update {
                it.copy(
                    isLoading = isInitial && it.lastSyncedMillis == null,
                    isRefreshing = isManual && !isInitial,
                    errorMessage = if (isManual) null else it.errorMessage
                )
            }
            when (val res = repository.fetchTables()) {
                is ApiResult.Success -> {
                    _connectionState.value = ConnectionState.CONNECTED
                    _tablesState.update {
                        it.copy(
                            tables = res.data,
                            isLoading = false,
                            isRefreshing = false,
                            errorMessage = null,
                            lastSyncedMillis = System.currentTimeMillis()
                        )
                    }
                    if (pendingLines.value.any { it.status == "PENDING" }) {
                        syncPendingQueue(manual = false)
                    }
                }
                is ApiResult.Unauthorized -> {
                    if (handleUnauthorized()) {
                        refreshTables(isInitial = false, isManual = false)
                    } else {
                        _tablesState.update { it.copy(isLoading = false, isRefreshing = false, errorMessage = res.message) }
                    }
                }
                is ApiResult.NetworkError -> {
                    _connectionState.value = ConnectionState.OFFLINE
                    _tablesState.update {
                        it.copy(isLoading = false, isRefreshing = false, errorMessage = WaiterRepository.BRANCH_OFFLINE_MESSAGE)
                    }
                }
                is ApiResult.HttpError -> {
                    _connectionState.value = ConnectionState.OFFLINE
                    _tablesState.update { it.copy(isLoading = false, isRefreshing = false, errorMessage = res.message) }
                }
                ApiResult.NotFound -> {
                    _tablesState.update {
                        it.copy(isLoading = false, isRefreshing = false, errorMessage = "Tables endpoint not found.")
                    }
                }
            }
        }
    }

    fun loadTableOrder(tableNumber: Int, isManual: Boolean = false) {
        viewModelScope.launch {
            val isSameTable = _tableDetailState.value.tableNumber == tableNumber
            _tableDetailState.update {
                it.copy(
                    tableNumber = tableNumber,
                    order = if (isSameTable) it.order else null,
                    isLoading = !isManual && (!isSameTable || it.lastSyncedMillis == null),
                    isRefreshing = isManual,
                    errorMessage = null
                )
            }
            when (val res = repository.fetchTableOrder(tableNumber)) {
                is ApiResult.Success -> {
                    _connectionState.value = ConnectionState.CONNECTED
                    _tableDetailState.update {
                        it.copy(
                            order = res.data,
                            isLoading = false,
                            isRefreshing = false,
                            errorMessage = null,
                            lastSyncedMillis = System.currentTimeMillis()
                        )
                    }
                    if (pendingLines.value.any { it.status == "PENDING" }) {
                        syncPendingQueue(manual = false)
                    }
                }
                is ApiResult.Unauthorized -> {
                    if (handleUnauthorized()) {
                        loadTableOrder(tableNumber, isManual = false)
                    } else {
                        _tableDetailState.update { it.copy(isLoading = false, isRefreshing = false, errorMessage = res.message) }
                    }
                }
                is ApiResult.NetworkError -> {
                    _connectionState.value = ConnectionState.OFFLINE
                    _tableDetailState.update {
                        it.copy(isLoading = false, isRefreshing = false, errorMessage = WaiterRepository.BRANCH_OFFLINE_MESSAGE)
                    }
                }
                is ApiResult.HttpError -> {
                    _tableDetailState.update { it.copy(isLoading = false, isRefreshing = false, errorMessage = res.message) }
                }
                ApiResult.NotFound -> {
                    _tableDetailState.update {
                        it.copy(
                            order = null,
                            isLoading = false,
                            isRefreshing = false,
                            errorMessage = null,
                            lastSyncedMillis = System.currentTimeMillis()
                        )
                    }
                }
            }
        }
    }

    fun sendKot(tableNumber: Int) {
        viewModelScope.launch {
            _tableDetailState.update { it.copy(isSendingKot = true, errorMessage = null) }
            when (val res = repository.sendKot(tableNumber)) {
                is ApiResult.Success -> {
                    _connectionState.value = ConnectionState.CONNECTED
                    _tableDetailState.update { it.copy(isSendingKot = false) }
                    _snackbarMessage.value = "KOT sent for Table $tableNumber"
                    loadTableOrder(tableNumber, isManual = false)
                }
                is ApiResult.Unauthorized -> {
                    if (handleUnauthorized()) {
                        _tableDetailState.update { it.copy(isSendingKot = false) }
                        sendKot(tableNumber)
                    } else {
                        _tableDetailState.update { it.copy(isSendingKot = false, errorMessage = res.message) }
                    }
                }
                is ApiResult.NetworkError -> {
                    _connectionState.value = ConnectionState.OFFLINE
                    _tableDetailState.update {
                        it.copy(isSendingKot = false, errorMessage = "Branch offline — could not send KOT.")
                    }
                }
                is ApiResult.HttpError -> {
                    _tableDetailState.update { it.copy(isSendingKot = false, errorMessage = res.message) }
                }
                ApiResult.NotFound -> {
                    _tableDetailState.update {
                        it.copy(isSendingKot = false, errorMessage = "No active order on Table $tableNumber.")
                    }
                }
            }
        }
    }

    fun removeOrderLine(tableNumber: Int, line: OrderLineDto) {
        viewModelScope.launch {
            _tableDetailState.update { it.copy(isUpdatingLines = true, errorMessage = null) }
            when (val res = repository.removeSyncedOrderLine(tableNumber, line)) {
                is ApiResult.Success -> {
                    _connectionState.value = ConnectionState.CONNECTED
                    _tableDetailState.update {
                        it.copy(
                            order = res.data,
                            isUpdatingLines = false,
                            lastSyncedMillis = System.currentTimeMillis()
                        )
                    }
                    _snackbarMessage.value = "Removed ${line.productName}"
                    refreshTables(isInitial = false, isManual = false)
                }
                is ApiResult.Unauthorized -> {
                    if (handleUnauthorized()) {
                        _tableDetailState.update { it.copy(isUpdatingLines = false) }
                        removeOrderLine(tableNumber, line)
                    } else {
                        _tableDetailState.update { it.copy(isUpdatingLines = false, errorMessage = res.message) }
                    }
                }
                is ApiResult.NetworkError -> {
                    _connectionState.value = ConnectionState.OFFLINE
                    _tableDetailState.update {
                        it.copy(
                            isUpdatingLines = false,
                            errorMessage = "Branch offline — could not remove item."
                        )
                    }
                }
                is ApiResult.HttpError -> {
                    _tableDetailState.update { it.copy(isUpdatingLines = false, errorMessage = res.message) }
                }
                ApiResult.NotFound -> {
                    _tableDetailState.update {
                        it.copy(order = null, isUpdatingLines = false)
                    }
                }
            }
        }
    }

    fun decreaseOrderLineQuantity(tableNumber: Int, line: OrderLineDto) {
        viewModelScope.launch {
            _tableDetailState.update { it.copy(isUpdatingLines = true, errorMessage = null) }
            when (val res = repository.decreaseSyncedOrderLineQuantity(tableNumber, line)) {
                is ApiResult.Success -> {
                    _connectionState.value = ConnectionState.CONNECTED
                    _tableDetailState.update {
                        it.copy(
                            order = res.data,
                            isUpdatingLines = false,
                            lastSyncedMillis = System.currentTimeMillis()
                        )
                    }
                    refreshTables(isInitial = false, isManual = false)
                }
                is ApiResult.Unauthorized -> {
                    if (handleUnauthorized()) {
                        _tableDetailState.update { it.copy(isUpdatingLines = false) }
                        decreaseOrderLineQuantity(tableNumber, line)
                    } else {
                        _tableDetailState.update { it.copy(isUpdatingLines = false, errorMessage = res.message) }
                    }
                }
                is ApiResult.NetworkError -> {
                    _connectionState.value = ConnectionState.OFFLINE
                    _tableDetailState.update {
                        it.copy(
                            isUpdatingLines = false,
                            errorMessage = "Branch offline — could not update quantity."
                        )
                    }
                }
                is ApiResult.HttpError -> {
                    _tableDetailState.update { it.copy(isUpdatingLines = false, errorMessage = res.message) }
                }
                ApiResult.NotFound -> {
                    _tableDetailState.update { it.copy(order = null, isUpdatingLines = false) }
                }
            }
        }
    }

    fun clearTable(tableNumber: Int) {
        viewModelScope.launch {
            _tableDetailState.update { it.copy(isClearingTable = true, errorMessage = null) }
            when (val res = repository.clearTableOrder(tableNumber)) {
                is ApiResult.Success -> {
                    _connectionState.value = ConnectionState.CONNECTED
                    _tableDetailState.update {
                        it.copy(
                            order = null,
                            isClearingTable = false,
                            lastSyncedMillis = System.currentTimeMillis()
                        )
                    }
                    _snackbarMessage.value = "Table $tableNumber cleared"
                    refreshTables(isInitial = false, isManual = false)
                }
                is ApiResult.Unauthorized -> {
                    if (handleUnauthorized()) {
                        _tableDetailState.update { it.copy(isClearingTable = false) }
                        clearTable(tableNumber)
                    } else {
                        _tableDetailState.update { it.copy(isClearingTable = false, errorMessage = res.message) }
                    }
                }
                is ApiResult.NetworkError -> {
                    _connectionState.value = ConnectionState.OFFLINE
                    _tableDetailState.update {
                        it.copy(isClearingTable = false, errorMessage = "Branch offline — could not clear table.")
                    }
                }
                is ApiResult.HttpError -> {
                    _tableDetailState.update { it.copy(isClearingTable = false, errorMessage = res.message) }
                }
                ApiResult.NotFound -> {
                    _tableDetailState.update { it.copy(order = null, isClearingTable = false) }
                    _snackbarMessage.value = "Table $tableNumber cleared"
                }
            }
        }
    }

    fun openMenuForTable(forceRefresh: Boolean = false) {
        viewModelScope.launch {
            val hasCache = menuState.value.products.isNotEmpty()
            _menuTransient.update {
                it.copy(
                    isLoading = !hasCache,
                    isRefreshing = forceRefresh && hasCache,
                    errorMessage = null,
                    addedCountThisVisit = if (!forceRefresh) 0 else it.addedCountThisVisit
                )
            }
            if (forceRefresh || !hasCache) {
                when (val res = repository.refreshCatalogIntoCache()) {
                    is ApiResult.Success -> {
                        _connectionState.value = ConnectionState.CONNECTED
                        val (categories, products) = res.data
                        val defaultCategory = categories.firstOrNull { category ->
                            products.any { product -> product.categoryId == category.id }
                        }?.id
                        _menuTransient.update {
                            it.copy(
                                isLoading = false,
                                isRefreshing = false,
                                isUsingCachedMenuOffline = false,
                                errorMessage = if (products.isEmpty()) {
                                    "No menu items — open desktop POS on Wi‑Fi, then pull to refresh."
                                } else {
                                    null
                                },
                                selectedCategoryId = it.selectedCategoryId ?: defaultCategory
                            )
                        }
                    }
                    is ApiResult.Unauthorized -> {
                        if (handleUnauthorized()) {
                            openMenuForTable(forceRefresh = true)
                        } else {
                            _menuTransient.update {
                                it.copy(isLoading = false, isRefreshing = false, errorMessage = res.message)
                            }
                        }
                    }
                    is ApiResult.NetworkError -> {
                        _connectionState.value = ConnectionState.OFFLINE
                        _menuTransient.update {
                            it.copy(
                                isLoading = false,
                                isRefreshing = false,
                                isUsingCachedMenuOffline = true,
                                errorMessage = if (menuState.value.products.isEmpty()) WaiterRepository.BRANCH_OFFLINE_MESSAGE else null
                            )
                        }
                    }
                    is ApiResult.HttpError -> {
                        _menuTransient.update {
                            it.copy(
                                isLoading = false,
                                isRefreshing = false,
                                isUsingCachedMenuOffline = menuState.value.products.isNotEmpty(),
                                errorMessage = res.message
                            )
                        }
                    }
                    ApiResult.NotFound -> {
                        _menuTransient.update {
                            it.copy(isLoading = false, isRefreshing = false, errorMessage = "Menu catalog not found.")
                        }
                    }
                }
            } else {
                _menuTransient.update {
                    it.copy(
                        isLoading = false,
                        isRefreshing = false,
                        isUsingCachedMenuOffline = _connectionState.value == ConnectionState.OFFLINE
                    )
                }
            }
        }
    }

    fun selectCategory(categoryId: String?) {
        _menuTransient.update { it.copy(selectedCategoryId = categoryId) }
    }

    fun updateSearchQuery(query: String) {
        _menuTransient.update { it.copy(searchQuery = query) }
    }

    fun addItemToTable(
        tableNumber: Int,
        product: ProductDto,
        quantity: Int,
        notes: String?,
        onDone: () -> Unit
    ) {
        viewModelScope.launch {
            _menuTransient.update { it.copy(isSubmitting = true, errorMessage = null) }
            when (val outcome = repository.addLineOrQueueOffline(tableNumber, product, quantity, notes)) {
                is AddLineOutcome.Synced -> {
                    _connectionState.value = ConnectionState.CONNECTED
                    if (outcome.order != null) {
                        _tableDetailState.update {
                            if (it.tableNumber == tableNumber) {
                                it.copy(order = outcome.order, lastSyncedMillis = System.currentTimeMillis())
                            } else {
                                it
                            }
                        }
                    } else {
                        loadTableOrder(tableNumber, isManual = false)
                    }
                    _menuTransient.update {
                        it.copy(
                            isSubmitting = false,
                            isUsingCachedMenuOffline = false,
                            addedCountThisVisit = it.addedCountThisVisit + quantity
                        )
                    }
                    _snackbarMessage.value = "Saved ${quantity}× ${product.name} to Table $tableNumber"
                    onDone()
                }
                is AddLineOutcome.QueuedOffline -> {
                    _connectionState.value = ConnectionState.OFFLINE
                    _menuTransient.update {
                        it.copy(
                            isSubmitting = false,
                            isUsingCachedMenuOffline = true,
                            addedCountThisVisit = it.addedCountThisVisit + quantity
                        )
                    }
                    _snackbarMessage.value = "Branch offline — queued ${quantity}× ${product.name} for Table $tableNumber."
                    onDone()
                }
                is AddLineOutcome.Unauthorized -> {
                    if (handleUnauthorized()) {
                        _menuTransient.update { it.copy(isSubmitting = false) }
                        addItemToTable(tableNumber, product, quantity, notes, onDone)
                    } else {
                        _menuTransient.update { it.copy(isSubmitting = false, errorMessage = outcome.message) }
                    }
                }
                is AddLineOutcome.Failed -> {
                    _menuTransient.update { it.copy(isSubmitting = false, errorMessage = outcome.message) }
                }
            }
        }
    }

    fun syncPendingQueue(manual: Boolean = true) {
        if (_isSyncingQueue.value) return
        viewModelScope.launch {
            _isSyncingQueue.value = true
            val summary = repository.syncPendingQueue(includeFailed = manual)
            _isSyncingQueue.value = false

            if (summary.hitUnauthorized) {
                handleUnauthorized()
                return@launch
            }
            if (summary.hitNetworkError) {
                _connectionState.value = ConnectionState.OFFLINE
                if (manual) {
                    _snackbarMessage.value = "Branch offline — queued items remain saved."
                }
                return@launch
            }
            if (summary.syncedCount > 0) {
                _connectionState.value = ConnectionState.CONNECTED
                _snackbarMessage.value = "Synced ${summary.syncedCount} queued order item${if (summary.syncedCount == 1) "" else "s"} to counter POS."
                refreshTables(isInitial = false, isManual = false)
                loadTableOrder(_tableDetailState.value.tableNumber, isManual = false)
            } else if (manual && summary.failedCount > 0) {
                _snackbarMessage.value = "${summary.failedCount} item(s) could not sync — check error details."
            } else if (manual && summary.remainingCount == 0) {
                _snackbarMessage.value = "All orders are synced with counter POS."
            }
        }
    }

    fun retryPendingLine(localId: Long) {
        viewModelScope.launch {
            _isSyncingQueue.value = true
            val summary = repository.retryPendingLine(localId)
            _isSyncingQueue.value = false
            if (summary.hitUnauthorized) {
                handleUnauthorized()
            } else if (summary.syncedCount > 0) {
                _connectionState.value = ConnectionState.CONNECTED
                _snackbarMessage.value = "Queued item synced to counter POS."
                loadTableOrder(_tableDetailState.value.tableNumber, isManual = false)
                refreshTables(isInitial = false, isManual = false)
            } else if (summary.hitNetworkError) {
                _connectionState.value = ConnectionState.OFFLINE
                _snackbarMessage.value = "Branch offline — item stays queued."
            }
        }
    }

    fun discardPendingLine(localId: Long) {
        viewModelScope.launch {
            repository.discardPendingLine(localId)
            _snackbarMessage.value = "Removed queued item."
        }
    }
}
