package com.example

import android.os.Bundle
import androidx.activity.ComponentActivity
import androidx.activity.compose.setContent
import androidx.activity.enableEdgeToEdge
import androidx.activity.viewModels
import androidx.compose.runtime.Composable
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.getValue
import androidx.lifecycle.compose.collectAsStateWithLifecycle
import androidx.navigation.NavType
import androidx.navigation.compose.NavHost
import androidx.navigation.compose.composable
import androidx.navigation.compose.rememberNavController
import androidx.navigation.navArgument
import com.example.ui.StartupDestination
import com.example.ui.WaiterViewModel
import com.example.ui.components.SessionExpiredDialog
import com.example.ui.screens.ConnectScreen
import com.example.ui.screens.QrPairingScreen
import com.example.ui.screens.MenuScreen
import com.example.ui.screens.SettingsScreen
import com.example.ui.screens.SplashScreen
import com.example.ui.screens.TableDetailScreen
import com.example.ui.screens.TablesScreen
import com.example.ui.theme.ChittibabuWaiterTheme

private object Routes {
    const val SPLASH = "splash"
    const val CONNECT = "connect"
    const val QR_PAIR = "qr_pair"
    const val TABLES = "tables"
    const val SETTINGS = "settings"
    const val TABLE_DETAIL = "table/{tableNumber}"
    const val MENU = "table/{tableNumber}/menu"

    fun tableDetail(tableNumber: Int) = "table/$tableNumber"
    fun menu(tableNumber: Int) = "table/$tableNumber/menu"
}

class MainActivity : ComponentActivity() {
    private val viewModel: WaiterViewModel by viewModels()

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        enableEdgeToEdge()
        setContent {
            ChittibabuWaiterTheme {
                ChittibabuWaiterApp(viewModel = viewModel)
            }
        }
    }
}

@Composable
private fun ChittibabuWaiterApp(viewModel: WaiterViewModel) {
    val navController = rememberNavController()
    val startupDestination by viewModel.startupDestination.collectAsStateWithLifecycle()
    val session by viewModel.session.collectAsStateWithLifecycle()
    val connectionState by viewModel.connectionState.collectAsStateWithLifecycle()
    val connectState by viewModel.connectState.collectAsStateWithLifecycle()
    val tablesState by viewModel.tablesState.collectAsStateWithLifecycle()
    val tableDetailState by viewModel.tableDetailState.collectAsStateWithLifecycle()
    val menuState by viewModel.menuState.collectAsStateWithLifecycle()
    val pendingLines by viewModel.pendingLines.collectAsStateWithLifecycle()
    val isSyncingQueue by viewModel.isSyncingQueue.collectAsStateWithLifecycle()
    val authFallbackRequired by viewModel.authFallbackRequired.collectAsStateWithLifecycle()
    val snackbarMessage by viewModel.snackbarMessage.collectAsStateWithLifecycle()

    LaunchedEffect(startupDestination) {
        val current = navController.currentBackStackEntry?.destination?.route
        if (current == Routes.SPLASH) {
            when (startupDestination) {
                StartupDestination.TABLES -> navController.navigate(Routes.TABLES) {
                    popUpTo(Routes.SPLASH) { inclusive = true }
                }
                StartupDestination.CONNECT -> navController.navigate(Routes.CONNECT) {
                    popUpTo(Routes.SPLASH) { inclusive = true }
                }
                StartupDestination.QR_PAIR -> navController.navigate(Routes.QR_PAIR) {
                    popUpTo(Routes.SPLASH) { inclusive = true }
                }
                StartupDestination.CHECKING -> Unit
            }
        }
    }

    NavHost(
        navController = navController,
        startDestination = Routes.SPLASH
    ) {
        composable(Routes.SPLASH) {
            SplashScreen()
        }

        composable(Routes.QR_PAIR) {
            QrPairingScreen(
                isConnecting = connectState.isChecking,
                errorMessage = connectState.errorMessage,
                onQrScanned = { raw ->
                    viewModel.applyQrPairingPayload(raw)
                }
            )
            LaunchedEffect(startupDestination) {
                if (startupDestination == StartupDestination.TABLES) {
                    navController.navigate(Routes.TABLES) {
                        popUpTo(Routes.QR_PAIR) { inclusive = true }
                    }
                } else if (startupDestination == StartupDestination.CONNECT) {
                    navController.navigate(Routes.CONNECT) {
                        popUpTo(Routes.QR_PAIR) { inclusive = true }
                    }
                }
            }
        }

        composable(Routes.CONNECT) {
            ConnectScreen(
                initialBranchUrl = session.branchBaseUrl,
                initialCloudUrl = session.cloudBaseUrl,
                state = connectState,
                onSaveUrls = viewModel::saveUrlsOnly,
                onConnectOrRetry = { branchUrl, cloudUrl ->
                    viewModel.saveAndConnect(branchUrl, cloudUrl) {
                        navController.navigate(Routes.TABLES) {
                            popUpTo(Routes.CONNECT) { inclusive = true }
                        }
                    }
                },
                onClearFallbackError = viewModel::clearFallbackError,
                onFallbackLogin = { branchUrl, cloudUrl, email, password ->
                    viewModel.loginFallback(branchUrl, cloudUrl, email, password) {
                        navController.navigate(Routes.TABLES) {
                            popUpTo(Routes.CONNECT) { inclusive = true }
                        }
                    }
                },
                onScanQr = {
                    navController.navigate(Routes.QR_PAIR)
                }
            )
        }

        composable(Routes.TABLES) {
            TablesScreen(
                state = tablesState,
                pendingLines = pendingLines,
                isSyncingQueue = isSyncingQueue,
                snackbarMessage = snackbarMessage,
                onClearSnackbar = viewModel::clearSnackbar,
                connectionState = connectionState,
                onStartPolling = viewModel::startTablesPolling,
                onStopPolling = viewModel::stopTablesPolling,
                onRefresh = { viewModel.refreshTables(isInitial = false, isManual = true) },
                onSyncQueue = { viewModel.syncPendingQueue(manual = true) },
                onRetryPendingLine = viewModel::retryPendingLine,
                onDiscardPendingLine = viewModel::discardPendingLine,
                onTableClick = { tableNumber ->
                    navController.navigate(Routes.tableDetail(tableNumber))
                },
                onSettingsClick = {
                    navController.navigate(Routes.SETTINGS)
                }
            )
        }

        composable(
            route = Routes.TABLE_DETAIL,
            arguments = listOf(navArgument("tableNumber") { type = NavType.IntType })
        ) { backStackEntry ->
            val tableNumber = backStackEntry.arguments?.getInt("tableNumber") ?: 1
            TableDetailScreen(
                tableNumber = tableNumber,
                state = tableDetailState,
                pendingLinesForTable = pendingLines.filter { it.tableNumber == tableNumber },
                isSyncingQueue = isSyncingQueue,
                snackbarMessage = snackbarMessage,
                onClearSnackbar = viewModel::clearSnackbar,
                connectionState = connectionState,
                onBack = { navController.popBackStack() },
                onRefresh = { viewModel.loadTableOrder(tableNumber, isManual = true) },
                onSyncQueue = { viewModel.syncPendingQueue(manual = true) },
                onRetryPendingLine = viewModel::retryPendingLine,
                onDiscardPendingLine = viewModel::discardPendingLine,
                onSendKot = { viewModel.sendKot(tableNumber) },
                onClearTable = { viewModel.clearTable(tableNumber) },
                onRemoveOrderLine = { line -> viewModel.removeOrderLine(tableNumber, line) },
                onDecreaseOrderLine = { line -> viewModel.decreaseOrderLineQuantity(tableNumber, line) },
                isUpdatingLines = tableDetailState.isUpdatingLines || tableDetailState.isClearingTable,
                onAddItems = { navController.navigate(Routes.menu(tableNumber)) }
            )
        }

        composable(
            route = Routes.MENU,
            arguments = listOf(navArgument("tableNumber") { type = NavType.IntType })
        ) { backStackEntry ->
            val tableNumber = backStackEntry.arguments?.getInt("tableNumber") ?: 1
            MenuScreen(
                tableNumber = tableNumber,
                state = menuState,
                snackbarMessage = snackbarMessage,
                onClearSnackbar = viewModel::clearSnackbar,
                onBack = { navController.popBackStack() },
                onOpenMenu = { force -> viewModel.openMenuForTable(forceRefresh = force) },
                onSelectCategory = viewModel::selectCategory,
                onSearchChange = viewModel::updateSearchQuery,
                onAddItem = { product, quantity, notes, onDone ->
                    viewModel.addItemToTable(tableNumber, product, quantity, notes, onDone)
                }
            )
        }

        composable(Routes.SETTINGS) {
            SettingsScreen(
                session = session,
                connectionState = connectionState,
                connectState = connectState,
                cachedProductCount = menuState.products.size,
                lastCatalogSyncMillis = menuState.lastCatalogSyncMillis,
                pendingQueueCount = pendingLines.size,
                isSyncingQueue = isSyncingQueue,
                onRefreshCatalog = { viewModel.openMenuForTable(forceRefresh = true) },
                onSyncQueue = { viewModel.syncPendingQueue(manual = true) },
                onBack = { navController.popBackStack() },
                onSaveUrls = viewModel::saveUrlsOnly,
                onReconnectLan = { branchUrl, cloudUrl ->
                    viewModel.saveAndConnect(branchUrl, cloudUrl)
                },
                onClearFallbackError = viewModel::clearFallbackError,
                onFallbackLogin = { branchUrl, cloudUrl, email, password ->
                    viewModel.loginFallback(branchUrl, cloudUrl, email, password) {
                        navController.navigate(Routes.TABLES) {
                            popUpTo(0) { inclusive = true }
                        }
                    }
                }
            )
        }
    }

    if (authFallbackRequired) {
        SessionExpiredDialog(
            onReLogin = {
                viewModel.dismissAuthFallbackDialog()
                navController.navigate(Routes.CONNECT) {
                    popUpTo(0) { inclusive = true }
                }
            }
        )
    }
}
