package com.example.data.store

import android.content.Context
import androidx.datastore.core.DataStore
import androidx.datastore.preferences.core.Preferences
import androidx.datastore.preferences.core.edit
import androidx.datastore.preferences.core.booleanPreferencesKey
import androidx.datastore.preferences.core.stringPreferencesKey
import androidx.datastore.preferences.core.stringSetPreferencesKey
import androidx.datastore.preferences.preferencesDataStore
import com.example.data.model.LoginResponse
import kotlinx.coroutines.flow.Flow
import kotlinx.coroutines.flow.first
import kotlinx.coroutines.flow.map

private val Context.waiterDataStore: DataStore<Preferences> by preferencesDataStore(
    name = "chittibabu_waiter_prefs"
)

data class SessionConfig(
    val branchBaseUrl: String = DEFAULT_BRANCH_URL,
    val cloudBaseUrl: String = DEFAULT_CLOUD_URL,
    val accessToken: String = "",
    val refreshToken: String = "",
    val accessTokenExpiresAtUtc: String = "",
    val userId: String = "",
    val organizationId: String = "",
    val branchId: String = "",
    val userEmail: String = "",
    val permissions: Set<String> = emptySet(),
    val isCounterPaired: Boolean = false
) {
    companion object {
        const val DEFAULT_BRANCH_URL = ""
        const val DEFAULT_CLOUD_URL = ""
    }

    val hasUrls: Boolean
        get() = isCounterPaired && branchBaseUrl.isNotBlank() && cloudBaseUrl.isNotBlank()

    val isLoggedIn: Boolean
        get() = accessToken.isNotBlank()

    val hasCatalogPermission: Boolean
        get() = permissions.isEmpty() || permissions.any {
            val p = it.removePrefix("perm:").lowercase()
            p == "catalog.write" || p == "catalog.read" || p == "*"
        }

    val hasOrdersPermission: Boolean
        get() = permissions.isEmpty() || permissions.any {
            val p = it.removePrefix("perm:").lowercase()
            p == "orders.write" || p == "*"
        }
}

class SettingsStore(private val context: Context) {
    private object Keys {
        val BRANCH_URL = stringPreferencesKey("branch_base_url")
        val CLOUD_URL = stringPreferencesKey("cloud_base_url")
        val ACCESS_TOKEN_ENC = stringPreferencesKey("access_token_enc")
        val REFRESH_TOKEN_ENC = stringPreferencesKey("refresh_token_enc")
        val TOKEN_EXPIRES = stringPreferencesKey("access_token_expires_utc")
        val USER_ID = stringPreferencesKey("user_id")
        val ORG_ID = stringPreferencesKey("organization_id")
        val BRANCH_ID = stringPreferencesKey("branch_id")
        val USER_EMAIL = stringPreferencesKey("user_email")
        val PERMISSIONS = stringSetPreferencesKey("permissions")
        val COUNTER_PAIRED = booleanPreferencesKey("counter_paired")
    }

    val sessionFlow: Flow<SessionConfig> = context.waiterDataStore.data.map { prefs ->
        val rawAccess = prefs[Keys.ACCESS_TOKEN_ENC].orEmpty()
        val rawRefresh = prefs[Keys.REFRESH_TOKEN_ENC].orEmpty()
        val paired = prefs[Keys.COUNTER_PAIRED] == true
        val savedBranch = prefs[Keys.BRANCH_URL].orEmpty().trim()
        val savedCloud = prefs[Keys.CLOUD_URL].orEmpty().trim()
        SessionConfig(
            branchBaseUrl = savedBranch,
            cloudBaseUrl = savedCloud,
            accessToken = if (rawAccess.isNotEmpty()) CryptoHelper.decrypt(rawAccess) else "",
            refreshToken = if (rawRefresh.isNotEmpty()) CryptoHelper.decrypt(rawRefresh) else "",
            accessTokenExpiresAtUtc = prefs[Keys.TOKEN_EXPIRES].orEmpty(),
            userId = prefs[Keys.USER_ID].orEmpty(),
            organizationId = prefs[Keys.ORG_ID].orEmpty(),
            branchId = prefs[Keys.BRANCH_ID].orEmpty(),
            userEmail = prefs[Keys.USER_EMAIL].orEmpty(),
            permissions = prefs[Keys.PERMISSIONS] ?: emptySet(),
            isCounterPaired = paired
        )
    }

    /** Existing installs that already logged in count as paired (no forced QR). */
    suspend fun migrateLegacyPairingIfNeeded() {
        context.waiterDataStore.edit { prefs ->
            if (prefs[Keys.COUNTER_PAIRED] == true) return@edit
            val hasToken = !prefs[Keys.ACCESS_TOKEN_ENC].isNullOrBlank()
            val hasUrls = !prefs[Keys.BRANCH_URL].isNullOrBlank() &&
                !prefs[Keys.CLOUD_URL].isNullOrBlank()
            if (hasToken && hasUrls) {
                prefs[Keys.COUNTER_PAIRED] = true
            }
        }
    }

    suspend fun getSnapshot(): SessionConfig = sessionFlow.first()

    suspend fun saveServerUrls(branchUrl: String, cloudUrl: String) {
        val cleanBranch = branchUrl.trim().trimEnd('/')
        val cleanCloud = cloudUrl.trim().trimEnd('/')
        context.waiterDataStore.edit { prefs ->
            prefs[Keys.BRANCH_URL] = cleanBranch
            prefs[Keys.CLOUD_URL] = cleanCloud
            prefs[Keys.COUNTER_PAIRED] = true
        }
    }

    suspend fun saveLoginSession(email: String, response: LoginResponse) {
        val encAccess = CryptoHelper.encrypt(response.accessToken)
        val encRefresh = response.refreshToken?.let { CryptoHelper.encrypt(it) }.orEmpty()
        context.waiterDataStore.edit { prefs ->
            prefs[Keys.ACCESS_TOKEN_ENC] = encAccess
            prefs[Keys.REFRESH_TOKEN_ENC] = encRefresh
            prefs[Keys.TOKEN_EXPIRES] = response.accessTokenExpiresAtUtc.orEmpty()
            prefs[Keys.USER_ID] = response.userId.orEmpty()
            prefs[Keys.ORG_ID] = response.organizationId.orEmpty()
            prefs[Keys.BRANCH_ID] = response.branchId.orEmpty()
            prefs[Keys.USER_EMAIL] = email.trim()
            prefs[Keys.PERMISSIONS] = response.permissions.orEmpty().toSet()
        }
    }

    suspend fun clearSession() {
        context.waiterDataStore.edit { prefs ->
            prefs.remove(Keys.ACCESS_TOKEN_ENC)
            prefs.remove(Keys.REFRESH_TOKEN_ENC)
            prefs.remove(Keys.TOKEN_EXPIRES)
            prefs.remove(Keys.USER_ID)
            prefs.remove(Keys.ORG_ID)
            prefs.remove(Keys.BRANCH_ID)
            prefs.remove(Keys.PERMISSIONS)
        }
    }
}
