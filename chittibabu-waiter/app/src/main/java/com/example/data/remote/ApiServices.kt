package com.example.data.remote

import com.example.data.model.AddLineRequest
import com.example.data.model.CategoryDto
import com.example.data.model.HealthResponse
import com.example.data.model.LoginRequest
import com.example.data.model.LoginResponse
import com.example.data.model.ProductDto
import com.example.data.model.TableOrderDto
import com.example.data.model.TableSummaryDto
import com.example.data.model.UpdateOrderRequest
import okhttp3.ResponseBody
import retrofit2.Response
import retrofit2.http.Body
import retrofit2.http.DELETE
import retrofit2.http.GET
import retrofit2.http.POST
import retrofit2.http.PUT
import retrofit2.http.Path

/** Counter menu (same as desktop POS) — always use Cloud API with Bearer token. */
interface CloudCatalogApi {
    @GET("api/v1/categories")
    suspend fun getCategories(): Response<List<CategoryDto>>

    @GET("api/v1/products")
    suspend fun getProducts(): Response<List<ProductDto>>
}

interface CloudAuthApi {
    @GET("health")
    suspend fun getHealth(): Response<HealthResponse>

    /**
     * Passwordless LAN access (counter PC Development mode).
     * Sends an empty POST body and returns accessToken / refreshToken / branchId.
     */
    @POST("api/v1/auth/lan-access")
    suspend fun lanAccess(): Response<LoginResponse>

    /** Optional fallback only if lan-access returns 404 or fails. */
    @POST("api/v1/auth/login")
    suspend fun login(@Body request: LoginRequest): Response<LoginResponse>
}

interface BranchApi {
    @GET("health")
    suspend fun getHealth(): Response<HealthResponse>

    @GET("api/v1/categories")
    suspend fun getCategories(): Response<List<CategoryDto>>

    @GET("api/v1/products")
    suspend fun getProducts(): Response<List<ProductDto>>

    @GET("api/v1/dining/tables")
    suspend fun getTables(): Response<List<TableSummaryDto>>

    @GET("api/v1/dining/tables/{tableNumber}/order")
    suspend fun getTableOrder(@Path("tableNumber") tableNumber: Int): Response<TableOrderDto>

    @PUT("api/v1/dining/tables/{tableNumber}/order")
    suspend fun updateTableOrder(
        @Path("tableNumber") tableNumber: Int,
        @Body request: UpdateOrderRequest
    ): Response<TableOrderDto>

    @POST("api/v1/dining/tables/{tableNumber}/lines")
    suspend fun addLineToTable(
        @Path("tableNumber") tableNumber: Int,
        @Body request: AddLineRequest
    ): Response<TableOrderDto>

    @POST("api/v1/dining/tables/{tableNumber}/kot")
    suspend fun sendKot(@Path("tableNumber") tableNumber: Int): Response<ResponseBody>

    @DELETE("api/v1/dining/tables/{tableNumber}/order")
    suspend fun clearTableOrder(@Path("tableNumber") tableNumber: Int): Response<ResponseBody>
}
