package com.example.ui.screens

import androidx.compose.animation.animateColorAsState
import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.background
import androidx.compose.foundation.clickable
import androidx.compose.foundation.layout.Arrangement
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.Column
import androidx.compose.foundation.layout.PaddingValues
import androidx.compose.foundation.layout.Row
import androidx.compose.foundation.layout.Spacer
import androidx.compose.foundation.layout.WindowInsets
import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.foundation.layout.fillMaxWidth
import androidx.compose.foundation.layout.height
import androidx.compose.foundation.layout.padding
import androidx.compose.foundation.layout.safeDrawing
import androidx.compose.foundation.layout.size
import androidx.compose.foundation.lazy.grid.GridCells
import androidx.compose.foundation.lazy.grid.GridItemSpan
import androidx.compose.foundation.lazy.grid.LazyVerticalGrid
import androidx.compose.foundation.lazy.grid.items
import androidx.compose.foundation.shape.CircleShape
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.outlined.ReceiptLong
import androidx.compose.material.icons.outlined.Refresh
import androidx.compose.material.icons.outlined.Restaurant
import androidx.compose.material.icons.outlined.Settings
import androidx.compose.material.icons.rounded.TableRestaurant
import androidx.compose.material3.Card
import androidx.compose.material3.CardDefaults
import androidx.compose.material3.CircularProgressIndicator
import androidx.compose.material3.ExperimentalMaterial3Api
import androidx.compose.material3.Icon
import androidx.compose.material3.IconButton
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Scaffold
import androidx.compose.material3.SnackbarDuration
import androidx.compose.material3.SnackbarHost
import androidx.compose.material3.SnackbarHostState
import androidx.compose.material3.SnackbarResult
import androidx.compose.material3.Surface
import androidx.compose.material3.Text
import androidx.compose.material3.TopAppBar
import androidx.compose.material3.TopAppBarDefaults
import androidx.compose.material3.pulltorefresh.PullToRefreshBox
import androidx.compose.runtime.Composable
import androidx.compose.runtime.DisposableEffect
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.remember
import androidx.compose.runtime.saveable.rememberSaveable
import androidx.compose.runtime.setValue
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.platform.testTag
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.style.TextOverflow
import androidx.compose.ui.unit.dp
import androidx.lifecycle.Lifecycle
import androidx.lifecycle.LifecycleEventObserver
import androidx.lifecycle.compose.LocalLifecycleOwner
import com.example.data.local.PendingOrderLineEntity
import com.example.data.model.TableSummaryDto
import com.example.ui.ConnectionState
import com.example.ui.TablesUiState
import com.example.ui.components.BranchStatusPill
import com.example.ui.components.PendingQueueSheet
import com.example.ui.components.PendingSyncBanner
import com.example.ui.theme.JetBrainsMonoFontFamily
import com.example.ui.theme.LocalSemanticColors
import com.example.ui.theme.OutfitFontFamily
import com.example.util.Formatters

@OptIn(ExperimentalMaterial3Api::class)
@Composable
fun TablesScreen(
    state: TablesUiState,
    pendingLines: List<PendingOrderLineEntity>,
    isSyncingQueue: Boolean,
    snackbarMessage: String?,
    onClearSnackbar: () -> Unit,
    connectionState: ConnectionState,
    onStartPolling: () -> Unit,
    onStopPolling: () -> Unit,
    onRefresh: () -> Unit,
    onSyncQueue: () -> Unit,
    onRetryPendingLine: (Long) -> Unit,
    onDiscardPendingLine: (Long) -> Unit,
    onTableClick: (Int) -> Unit,
    onSettingsClick: () -> Unit
) {
    val lifecycleOwner = LocalLifecycleOwner.current
    val snackbarHostState = remember { SnackbarHostState() }
    var showQueueSheet by rememberSaveable { mutableStateOf(false) }

    DisposableEffect(lifecycleOwner) {
        val observer = LifecycleEventObserver { _, event ->
            when (event) {
                Lifecycle.Event.ON_RESUME -> onStartPolling()
                Lifecycle.Event.ON_PAUSE -> onStopPolling()
                else -> Unit
            }
        }
        lifecycleOwner.lifecycle.addObserver(observer)
        onDispose {
            lifecycleOwner.lifecycle.removeObserver(observer)
            onStopPolling()
        }
    }

    LaunchedEffect(snackbarMessage) {
        if (!snackbarMessage.isNullOrBlank()) {
            snackbarHostState.showSnackbar(
                message = snackbarMessage,
                duration = SnackbarDuration.Short
            )
            onClearSnackbar()
        }
    }

    LaunchedEffect(state.errorMessage) {
        val err = state.errorMessage
        if (!err.isNullOrBlank()) {
            val result = snackbarHostState.showSnackbar(
                message = err,
                actionLabel = "Retry",
                duration = SnackbarDuration.Short
            )
            if (result == SnackbarResult.ActionPerformed) {
                onRefresh()
            }
        }
    }

    val pendingByTable = remember(pendingLines) {
        pendingLines.groupBy { it.tableNumber }
    }

    val occupiedCount = state.tables.count { it.isOccupied }
    val freeCount = state.tables.size - occupiedCount
    val openValue = state.tables.sumOf { if (it.isOccupied) it.grandTotal else 0.0 }

    Scaffold(
        contentWindowInsets = WindowInsets.safeDrawing,
        containerColor = MaterialTheme.colorScheme.background,
        snackbarHost = { SnackbarHost(snackbarHostState) },
        topBar = {
            TopAppBar(
                colors = TopAppBarDefaults.topAppBarColors(
                    containerColor = MaterialTheme.colorScheme.background,
                    titleContentColor = MaterialTheme.colorScheme.onBackground
                ),
                title = {
                    Column {
                        Text(
                            text = "Chittibabu",
                            style = MaterialTheme.typography.titleLarge,
                            fontWeight = FontWeight.Bold,
                            maxLines = 1,
                            overflow = TextOverflow.Ellipsis
                        )
                        Row(
                            verticalAlignment = Alignment.CenterVertically,
                            horizontalArrangement = Arrangement.spacedBy(8.dp)
                        ) {
                            BranchStatusPill(state = connectionState, compact = true)
                            if (state.lastSyncedMillis != null) {
                                Text(
                                    text = Formatters.shortClock(state.lastSyncedMillis),
                                    fontFamily = JetBrainsMonoFontFamily,
                                    style = MaterialTheme.typography.labelSmall,
                                    color = MaterialTheme.colorScheme.onSurfaceVariant
                                )
                            }
                        }
                    }
                },
                actions = {
                    IconButton(
                        onClick = onRefresh,
                        modifier = Modifier.testTag("tables_refresh_button")
                    ) {
                        Icon(
                            imageVector = Icons.Outlined.Refresh,
                            contentDescription = "Refresh tables"
                        )
                    }
                    IconButton(
                        onClick = onSettingsClick,
                        modifier = Modifier.testTag("tables_settings_button")
                    ) {
                        Icon(
                            imageVector = Icons.Outlined.Settings,
                            contentDescription = "Settings"
                        )
                    }
                }
            )
        }
    ) { innerPadding ->
        PullToRefreshBox(
            isRefreshing = state.isRefreshing,
            onRefresh = onRefresh,
            modifier = Modifier
                .fillMaxSize()
                .padding(innerPadding)
        ) {
            if (state.isLoading && state.lastSyncedMillis == null) {
                Box(modifier = Modifier.fillMaxSize(), contentAlignment = Alignment.Center) {
                    Column(
                        horizontalAlignment = Alignment.CenterHorizontally,
                        verticalArrangement = Arrangement.spacedBy(12.dp)
                    ) {
                        CircularProgressIndicator()
                        Text(
                            text = "Loading tables 1–8…",
                            style = MaterialTheme.typography.bodyMedium,
                            color = MaterialTheme.colorScheme.onSurfaceVariant
                        )
                    }
                }
            } else {
                LazyVerticalGrid(
                    columns = GridCells.Adaptive(minSize = 156.dp),
                    contentPadding = PaddingValues(
                        start = 16.dp,
                        end = 16.dp,
                        top = 8.dp,
                        bottom = 28.dp
                    ),
                    horizontalArrangement = Arrangement.spacedBy(12.dp),
                    verticalArrangement = Arrangement.spacedBy(12.dp),
                    modifier = Modifier
                        .fillMaxSize()
                        .testTag("tables_grid")
                ) {
                    if (pendingLines.isNotEmpty()) {
                        item(span = { GridItemSpan(maxLineSpan) }) {
                            PendingSyncBanner(
                                pendingLines = pendingLines,
                                isSyncing = isSyncingQueue,
                                onSyncNow = onSyncQueue,
                                onViewQueue = { showQueueSheet = true }
                            )
                        }
                    }

                    item(span = { GridItemSpan(maxLineSpan) }) {
                        SummaryRibbon(
                            occupiedCount = occupiedCount,
                            freeCount = freeCount,
                            openValue = openValue
                        )
                    }

                    item(span = { GridItemSpan(maxLineSpan) }) {
                        Row(
                            modifier = Modifier
                                .fillMaxWidth()
                                .padding(top = 4.dp, bottom = 2.dp),
                            horizontalArrangement = Arrangement.SpaceBetween,
                            verticalAlignment = Alignment.CenterVertically
                        ) {
                            Text(
                                text = "Dine-in Tables (1–8)",
                                style = MaterialTheme.typography.titleMedium,
                                color = MaterialTheme.colorScheme.onBackground
                            )
                            Text(
                                text = "Auto-refresh 5s",
                                style = MaterialTheme.typography.labelSmall,
                                color = MaterialTheme.colorScheme.onSurfaceVariant
                            )
                        }
                    }

                    items(state.tables, key = { it.tableNumber }) { table ->
                        val queuedQty = pendingByTable[table.tableNumber]?.sumOf { it.quantity } ?: 0
                        TableCard(
                            table = table,
                            queuedQty = queuedQty,
                            onClick = { onTableClick(table.tableNumber) }
                        )
                    }
                }
            }
        }
    }

    if (showQueueSheet) {
        PendingQueueSheet(
            pendingLines = pendingLines,
            isSyncing = isSyncingQueue,
            onDismiss = { showQueueSheet = false },
            onSyncAll = onSyncQueue,
            onRetryItem = onRetryPendingLine,
            onDiscardItem = onDiscardPendingLine
        )
    }
}

@Composable
private fun SummaryRibbon(
    occupiedCount: Int,
    freeCount: Int,
    openValue: Double
) {
    val semantic = LocalSemanticColors.current
    Card(
        shape = RoundedCornerShape(20.dp),
        colors = CardDefaults.cardColors(containerColor = MaterialTheme.colorScheme.surface),
        border = BorderStroke(1.dp, MaterialTheme.colorScheme.outlineVariant)
    ) {
        Row(
            modifier = Modifier
                .fillMaxWidth()
                .padding(vertical = 14.dp, horizontal = 12.dp),
            horizontalArrangement = Arrangement.SpaceEvenly,
            verticalAlignment = Alignment.CenterVertically
        ) {
            SummaryStat(
                label = "Occupied",
                value = occupiedCount.toString(),
                valueColor = semantic.occupied
            )
            Box(
                modifier = Modifier
                    .size(width = 1.dp, height = 34.dp)
                    .background(MaterialTheme.colorScheme.outlineVariant)
            )
            SummaryStat(
                label = "Free",
                value = freeCount.toString(),
                valueColor = semantic.connected
            )
            Box(
                modifier = Modifier
                    .size(width = 1.dp, height = 34.dp)
                    .background(MaterialTheme.colorScheme.outlineVariant)
            )
            SummaryStat(
                label = "Open Value",
                value = Formatters.inr(openValue),
                valueColor = MaterialTheme.colorScheme.primary
            )
        }
    }
}

@Composable
private fun SummaryStat(
    label: String,
    value: String,
    valueColor: androidx.compose.ui.graphics.Color
) {
    Column(horizontalAlignment = Alignment.CenterHorizontally) {
        Text(
            text = value,
            fontFamily = OutfitFontFamily,
            style = MaterialTheme.typography.titleLarge,
            fontWeight = FontWeight.Bold,
            color = valueColor,
            maxLines = 1
        )
        Text(
            text = label,
            style = MaterialTheme.typography.bodySmall,
            color = MaterialTheme.colorScheme.onSurfaceVariant
        )
    }
}

@Composable
private fun TableCard(
    table: TableSummaryDto,
    queuedQty: Int,
    onClick: () -> Unit
) {
    val semantic = LocalSemanticColors.current
    val occupied = table.isOccupied
    val cardBg by animateColorAsState(
        targetValue = if (occupied) {
            semantic.occupiedContainer.copy(alpha = 0.55f)
        } else if (queuedQty > 0) {
            semantic.warningContainer.copy(alpha = 0.45f)
        } else {
            MaterialTheme.colorScheme.surface
        },
        label = "table_card_bg"
    )
    val borderColor = when {
        queuedQty > 0 -> semantic.warning.copy(alpha = 0.65f)
        occupied -> semantic.occupied.copy(alpha = 0.55f)
        else -> MaterialTheme.colorScheme.outlineVariant
    }

    Card(
        shape = RoundedCornerShape(22.dp),
        colors = CardDefaults.cardColors(containerColor = cardBg),
        border = BorderStroke(if (occupied || queuedQty > 0) 1.5.dp else 1.dp, borderColor),
        elevation = CardDefaults.cardElevation(defaultElevation = if (occupied) 2.dp else 0.dp),
        modifier = Modifier
            .fillMaxWidth()
            .height(176.dp)
            .clip(RoundedCornerShape(22.dp))
            .clickable(onClick = onClick)
            .testTag("table_card_${table.tableNumber}")
    ) {
        Column(
            modifier = Modifier
                .fillMaxSize()
                .padding(14.dp),
            verticalArrangement = Arrangement.SpaceBetween
        ) {
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.SpaceBetween,
                verticalAlignment = Alignment.Top
            ) {
                Row(
                    verticalAlignment = Alignment.CenterVertically,
                    horizontalArrangement = Arrangement.spacedBy(8.dp)
                ) {
                    Box(
                        modifier = Modifier
                            .size(38.dp)
                            .clip(CircleShape)
                            .background(
                                if (occupied) {
                                    MaterialTheme.colorScheme.primary
                                } else {
                                    semantic.connectedContainer
                                }
                            ),
                        contentAlignment = Alignment.Center
                    ) {
                        Text(
                            text = "${table.tableNumber}",
                            fontFamily = OutfitFontFamily,
                            style = MaterialTheme.typography.titleLarge,
                            fontWeight = FontWeight.Bold,
                            color = if (occupied) {
                                MaterialTheme.colorScheme.onPrimary
                            } else {
                                semantic.onConnectedContainer
                            }
                        )
                    }
                    Column {
                        Text(
                            text = "Table ${table.tableNumber}",
                            style = MaterialTheme.typography.titleSmall,
                            color = MaterialTheme.colorScheme.onSurface
                        )
                        if (queuedQty > 0) {
                            Text(
                                text = "+$queuedQty queued",
                                style = MaterialTheme.typography.labelSmall,
                                fontWeight = FontWeight.Bold,
                                color = semantic.warning
                            )
                        } else {
                            val rel = Formatters.relativeUpdated(table.updatedAtUtc)
                            if (occupied && rel != null) {
                                Text(
                                    text = rel,
                                    style = MaterialTheme.typography.labelSmall,
                                    color = MaterialTheme.colorScheme.onSurfaceVariant
                                )
                            }
                        }
                    }
                }
            }

            if (occupied) {
                Column(verticalArrangement = Arrangement.spacedBy(6.dp)) {
                    Row(
                        horizontalArrangement = Arrangement.spacedBy(6.dp),
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        Surface(
                            shape = RoundedCornerShape(8.dp),
                            color = MaterialTheme.colorScheme.primary
                        ) {
                            Text(
                                text = if (table.itemCount == 1) "1 item" else "${table.itemCount} items",
                                style = MaterialTheme.typography.labelMedium,
                                color = MaterialTheme.colorScheme.onPrimary,
                                modifier = Modifier.padding(horizontal = 8.dp, vertical = 3.dp)
                            )
                        }
                        Text(
                            text = Formatters.inr(table.grandTotal),
                            fontFamily = OutfitFontFamily,
                            style = MaterialTheme.typography.titleLarge,
                            fontWeight = FontWeight.Bold,
                            color = MaterialTheme.colorScheme.onSurface,
                            maxLines = 1
                        )
                    }

                    val previewText = when {
                        table.itemNames.isEmpty() -> "Order in progress"
                        table.itemNames.size <= 2 -> table.itemNames.joinToString("\n")
                        else -> "${table.itemNames.take(2).joinToString("\n")} +${table.itemNames.size - 2} more"
                    }
                    Text(
                        text = previewText,
                        style = MaterialTheme.typography.bodySmall,
                        color = MaterialTheme.colorScheme.onSurfaceVariant,
                        maxLines = 2,
                        overflow = TextOverflow.Ellipsis
                    )
                }
            } else {
                Column(verticalArrangement = Arrangement.spacedBy(6.dp)) {
                    Surface(
                        shape = RoundedCornerShape(8.dp),
                        color = semantic.connectedContainer,
                        border = BorderStroke(1.dp, semantic.connected.copy(alpha = 0.25f))
                    ) {
                        Row(
                            modifier = Modifier.padding(horizontal = 8.dp, vertical = 4.dp),
                            verticalAlignment = Alignment.CenterVertically,
                            horizontalArrangement = Arrangement.spacedBy(4.dp)
                        ) {
                            Icon(
                                imageVector = Icons.Rounded.TableRestaurant,
                                contentDescription = null,
                                tint = semantic.onConnectedContainer,
                                modifier = Modifier.size(14.dp)
                            )
                            Text(
                                text = "Empty",
                                style = MaterialTheme.typography.labelMedium,
                                color = semantic.onConnectedContainer
                            )
                        }
                    }
                    Text(
                        text = "Tap to start order",
                        style = MaterialTheme.typography.bodySmall,
                        color = MaterialTheme.colorScheme.onSurfaceVariant
                    )
                }
            }
        }
    }
}
