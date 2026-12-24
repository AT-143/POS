package com.example.data.local

import androidx.room.Dao
import androidx.room.Insert
import androidx.room.OnConflictStrategy
import androidx.room.Query
import androidx.room.Transaction
import androidx.room.Update
import kotlinx.coroutines.flow.Flow

@Dao
interface WaiterDao {
    // --- Menu Catalog Cache ---

    @Query("SELECT * FROM categories WHERE isActive = 1 ORDER BY COALESCE(displayOrder, 999999), LOWER(name)")
    fun observeCategories(): Flow<List<CategoryEntity>>

    @Query("SELECT * FROM products WHERE isActive = 1 AND isAvailable = 1 ORDER BY LOWER(name)")
    fun observeProducts(): Flow<List<ProductEntity>>

    @Query("SELECT MAX(updatedAtMillis) FROM products")
    fun observeLastCatalogSyncMillis(): Flow<Long?>

    @Insert(onConflict = OnConflictStrategy.REPLACE)
    suspend fun insertCategories(categories: List<CategoryEntity>)

    @Insert(onConflict = OnConflictStrategy.REPLACE)
    suspend fun insertProducts(products: List<ProductEntity>)

    @Query("DELETE FROM categories")
    suspend fun clearCategories()

    @Query("DELETE FROM products")
    suspend fun clearProducts()

    @Transaction
    suspend fun replaceCatalog(
        categories: List<CategoryEntity>,
        products: List<ProductEntity>
    ) {
        clearCategories()
        clearProducts()
        if (categories.isNotEmpty()) insertCategories(categories)
        if (products.isNotEmpty()) insertProducts(products)
    }

    // --- Offline Order Line Queue ---

    @Query("SELECT * FROM pending_order_lines ORDER BY createdAtMillis ASC, localId ASC")
    fun observeAllPendingLines(): Flow<List<PendingOrderLineEntity>>

    @Query("SELECT * FROM pending_order_lines WHERE tableNumber = :tableNumber ORDER BY createdAtMillis ASC, localId ASC")
    fun observePendingLinesForTable(tableNumber: Int): Flow<List<PendingOrderLineEntity>>

    @Query("SELECT COUNT(*) FROM pending_order_lines")
    fun observePendingCount(): Flow<Int>

    @Query("SELECT * FROM pending_order_lines ORDER BY createdAtMillis ASC, localId ASC")
    suspend fun getAllPendingLinesOnce(): List<PendingOrderLineEntity>

    @Query("SELECT * FROM pending_order_lines WHERE localId = :localId LIMIT 1")
    suspend fun getPendingLineById(localId: Long): PendingOrderLineEntity?

    @Insert(onConflict = OnConflictStrategy.REPLACE)
    suspend fun insertPendingLine(line: PendingOrderLineEntity): Long

    @Update
    suspend fun updatePendingLine(line: PendingOrderLineEntity)

    @Query("DELETE FROM pending_order_lines WHERE localId = :localId")
    suspend fun deletePendingLineById(localId: Long)

    @Query("UPDATE pending_order_lines SET status = :pendingStatus, lastError = NULL WHERE status = :syncingStatus")
    suspend fun resetStuckSyncing(
        pendingStatus: String = QueueStatus.PENDING,
        syncingStatus: String = QueueStatus.SYNCING
    )

    @Query("UPDATE pending_order_lines SET status = :pendingStatus, lastError = NULL WHERE status = :failedStatus")
    suspend fun resetFailedToPending(
        pendingStatus: String = QueueStatus.PENDING,
        failedStatus: String = QueueStatus.FAILED
    )
}
