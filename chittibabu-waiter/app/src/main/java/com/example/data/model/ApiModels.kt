package com.example.data.model

import com.squareup.moshi.Json
import com.squareup.moshi.JsonClass

@JsonClass(generateAdapter = true)
data class HealthResponse(
    @Json(name = "status") val status: String? = null,
    @Json(name = "timestamp") val timestamp: String? = null
) {
    val isHealthy: Boolean
        get() = status.equals("Healthy", ignoreCase = true)
}

@JsonClass(generateAdapter = true)
data class LoginRequest(
    @Json(name = "email") val email: String,
    @Json(name = "password") val password: String
)

@JsonClass(generateAdapter = true)
data class LoginResponse(
    @Json(name = "accessToken") val accessToken: String,
    @Json(name = "refreshToken") val refreshToken: String? = null,
    @Json(name = "accessTokenExpiresAtUtc") val accessTokenExpiresAtUtc: String? = null,
    @Json(name = "userId") val userId: String? = null,
    @Json(name = "organizationId") val organizationId: String? = null,
    @Json(name = "branchId") val branchId: String? = null,
    @Json(name = "permissions") val permissions: List<String>? = emptyList()
)

@JsonClass(generateAdapter = true)
data class CategoryDto(
    @Json(name = "id") val id: String,
    @Json(name = "name") val name: String,
    /** ASP.NET Cloud/Branch API uses sortOrder; older builds used displayOrder. */
    @Json(name = "sortOrder") val sortOrder: Int? = null,
    @Json(name = "displayOrder") val displayOrder: Int? = null,
    @Json(name = "isActive") val isActive: Boolean? = true
) {
    fun resolvedSortOrder(): Int = sortOrder ?: displayOrder ?: Int.MAX_VALUE
}

@JsonClass(generateAdapter = true)
data class ProductDto(
    @Json(name = "id") val id: String,
    @Json(name = "name") val name: String,
    @Json(name = "categoryId") val categoryId: String? = null,
    @Json(name = "categoryName") val categoryName: String? = null,
    @Json(name = "dineInBasePrice") val dineInBasePrice: Double? = null,
    @Json(name = "basePrice") val basePrice: Double? = null,
    @Json(name = "isActive") val isActive: Boolean? = true,
    @Json(name = "isAvailable") val isAvailable: Boolean? = true,
    @Json(name = "isVeg") val isVeg: Boolean? = null,
    @Json(name = "description") val description: String? = null
) {
    val effectivePrice: Double
        get() = dineInBasePrice ?: basePrice ?: 0.0

    val isOrderable: Boolean
        get() = (isActive != false) && (isAvailable != false)
}

@JsonClass(generateAdapter = true)
data class TableSummaryDto(
    @Json(name = "tableNumber") val tableNumber: Int,
    @Json(name = "isOccupied") val isOccupied: Boolean = false,
    @Json(name = "itemCount") val itemCount: Int = 0,
    @Json(name = "grandTotal") val grandTotal: Double = 0.0,
    @Json(name = "itemNames") val itemNames: List<String> = emptyList(),
    @Json(name = "updatedAtUtc") val updatedAtUtc: String? = null
)

@JsonClass(generateAdapter = true)
data class OrderLineDto(
    @Json(name = "productId") val productId: String,
    @Json(name = "productName") val productName: String = "",
    @Json(name = "unitPrice") val unitPrice: Double = 0.0,
    @Json(name = "quantity") val quantity: Int = 1,
    @Json(name = "notes") val notes: String? = null
) {
    val lineTotal: Double
        get() = unitPrice * quantity
}

@JsonClass(generateAdapter = true)
data class TableOrderDto(
    @Json(name = "tableNumber") val tableNumber: Int,
    @Json(name = "orderType") val orderType: String? = "DineIn",
    @Json(name = "billNumber") val billNumber: String? = null,
    @Json(name = "tokenNumber") val tokenNumber: String? = null,
    @Json(name = "discountAmount") val discountAmount: Double = 0.0,
    @Json(name = "isGstEnabled") val isGstEnabled: Boolean = false,
    @Json(name = "lines") val lines: List<OrderLineDto> = emptyList(),
    @Json(name = "updatedAtUtc") val updatedAtUtc: String? = null
) {
    val subtotal: Double
        get() = lines.sumOf { it.lineTotal }

    val totalItems: Int
        get() = lines.sumOf { it.quantity }
}

@JsonClass(generateAdapter = true)
data class AddLineRequest(
    @Json(name = "productId") val productId: String,
    @Json(name = "quantity") val quantity: Int,
    @Json(name = "notes") val notes: String? = null
)

@JsonClass(generateAdapter = true)
data class UpdateOrderLineRequest(
    @Json(name = "productId") val productId: String,
    @Json(name = "productName") val productName: String = "",
    @Json(name = "unitPrice") val unitPrice: Double = 0.0,
    @Json(name = "quantity") val quantity: Int,
    @Json(name = "notes") val notes: String? = null
)

@JsonClass(generateAdapter = true)
data class UpdateOrderRequest(
    @Json(name = "lines") val lines: List<UpdateOrderLineRequest>,
    @Json(name = "merge") val merge: Boolean = true
)

sealed interface ApiResult<out T> {
    data class Success<T>(val data: T) : ApiResult<T>
    data object NotFound : ApiResult<Nothing>
    data class Unauthorized(val message: String) : ApiResult<Nothing>
    data class NetworkError(val message: String, val isTimeout: Boolean = false) : ApiResult<Nothing>
    data class HttpError(val code: Int, val message: String) : ApiResult<Nothing>
}
