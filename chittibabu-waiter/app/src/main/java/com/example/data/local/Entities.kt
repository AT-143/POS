package com.example.data.local

import androidx.room.Entity
import androidx.room.PrimaryKey
import com.example.data.model.CategoryDto
import com.example.data.model.ProductDto

object QueueStatus {
    const val PENDING = "PENDING"
    const val SYNCING = "SYNCING"
    const val FAILED = "FAILED"
}

@Entity(tableName = "categories")
data class CategoryEntity(
    @PrimaryKey val id: String,
    val name: String,
    val displayOrder: Int?,
    val isActive: Boolean,
    val updatedAtMillis: Long
)

@Entity(tableName = "products")
data class ProductEntity(
    @PrimaryKey val id: String,
    val name: String,
    val categoryId: String?,
    val categoryName: String?,
    val dineInBasePrice: Double?,
    val basePrice: Double?,
    val isActive: Boolean,
    val isAvailable: Boolean,
    val isVeg: Boolean?,
    val description: String?,
    val updatedAtMillis: Long
)

@Entity(tableName = "pending_order_lines")
data class PendingOrderLineEntity(
    @PrimaryKey(autoGenerate = true) val localId: Long = 0,
    val tableNumber: Int,
    val productId: String,
    val productName: String,
    val unitPrice: Double,
    val quantity: Int,
    val notes: String?,
    val status: String = QueueStatus.PENDING,
    val retryCount: Int = 0,
    val lastError: String? = null,
    val createdAtMillis: Long = System.currentTimeMillis()
) {
    val lineTotal: Double
        get() = unitPrice * quantity
}

fun CategoryDto.toEntity(syncedAtMillis: Long): CategoryEntity = CategoryEntity(
    id = id,
    name = name,
    displayOrder = sortOrder ?: displayOrder,
    isActive = isActive != false,
    updatedAtMillis = syncedAtMillis
)

fun CategoryEntity.toDto(): CategoryDto = CategoryDto(
    id = id,
    name = name,
    displayOrder = displayOrder,
    isActive = isActive
)

fun ProductDto.toEntity(syncedAtMillis: Long): ProductEntity = ProductEntity(
    id = id,
    name = name,
    categoryId = categoryId,
    categoryName = categoryName,
    dineInBasePrice = dineInBasePrice,
    basePrice = basePrice,
    isActive = isActive != false,
    isAvailable = isAvailable != false,
    isVeg = isVeg,
    description = description,
    updatedAtMillis = syncedAtMillis
)

fun ProductEntity.toDto(): ProductDto = ProductDto(
    id = id,
    name = name,
    categoryId = categoryId,
    categoryName = categoryName,
    dineInBasePrice = dineInBasePrice,
    basePrice = basePrice,
    isActive = isActive,
    isAvailable = isAvailable,
    isVeg = isVeg,
    description = description
)
