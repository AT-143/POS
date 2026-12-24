package com.example.data.remote

import com.squareup.moshi.Moshi
import com.squareup.moshi.kotlin.reflect.KotlinJsonAdapterFactory
import okhttp3.HttpUrl.Companion.toHttpUrlOrNull
import okhttp3.Interceptor
import okhttp3.OkHttpClient
import okhttp3.logging.HttpLoggingInterceptor
import retrofit2.Retrofit
import retrofit2.converter.moshi.MoshiConverterFactory
import java.util.concurrent.TimeUnit

object ApiClientFactory {
    private val moshi: Moshi = Moshi.Builder()
        .addLast(KotlinJsonAdapterFactory())
        .build()

    private val loggingInterceptor: HttpLoggingInterceptor = HttpLoggingInterceptor().apply {
        level = HttpLoggingInterceptor.Level.BASIC
    }

    fun normalizeBaseUrl(raw: String): String {
        val trimmed = raw.trim().trimEnd('/')
        return if (trimmed.isEmpty()) "" else trimmed
    }

    fun validateServerUrl(raw: String): String? {
        val cleaned = normalizeBaseUrl(raw)
        if (cleaned.isEmpty()) return "URL is required"
        if (!cleaned.startsWith("http://", ignoreCase = true) &&
            !cleaned.startsWith("https://", ignoreCase = true)
        ) {
            return "Include http:// (e.g. http://192.168.0.135:5030)"
        }
        val parsed = cleaned.toHttpUrlOrNull() ?: return "Enter a valid URL (e.g. http://192.168.0.135:5030)"
        if (parsed.host.isBlank()) return "Enter a valid IP or hostname"
        return null
    }

    private fun toRetrofitBaseUrl(baseUrl: String): String {
        val clean = normalizeBaseUrl(baseUrl)
        return "$clean/"
    }

    fun createCloudAuthApi(cloudBaseUrl: String): CloudAuthApi {
        val client = OkHttpClient.Builder()
            .connectTimeout(6, TimeUnit.SECONDS)
            .readTimeout(10, TimeUnit.SECONDS)
            .writeTimeout(10, TimeUnit.SECONDS)
            .addInterceptor(loggingInterceptor)
            .build()

        return Retrofit.Builder()
            .baseUrl(toRetrofitBaseUrl(cloudBaseUrl))
            .client(client)
            .addConverterFactory(MoshiConverterFactory.create(moshi))
            .build()
            .create(CloudAuthApi::class.java)
    }

    fun createCloudCatalogApi(cloudBaseUrl: String, tokenProvider: () -> String): CloudCatalogApi {
        val authInterceptor = Interceptor { chain ->
            val token = tokenProvider()
            val original = chain.request()
            val builder = original.newBuilder()
                .header("Accept", "application/json")
            if (token.isNotBlank()) {
                builder.header("Authorization", "Bearer $token")
            }
            chain.proceed(builder.build())
        }

        val client = OkHttpClient.Builder()
            .connectTimeout(6, TimeUnit.SECONDS)
            .readTimeout(12, TimeUnit.SECONDS)
            .writeTimeout(12, TimeUnit.SECONDS)
            .addInterceptor(authInterceptor)
            .addInterceptor(loggingInterceptor)
            .build()

        return Retrofit.Builder()
            .baseUrl(toRetrofitBaseUrl(cloudBaseUrl))
            .client(client)
            .addConverterFactory(MoshiConverterFactory.create(moshi))
            .build()
            .create(CloudCatalogApi::class.java)
    }

    fun createBranchApi(branchBaseUrl: String, tokenProvider: () -> String): BranchApi {
        val authInterceptor = Interceptor { chain ->
            val token = tokenProvider()
            val original = chain.request()
            val builder = original.newBuilder()
                .header("Accept", "application/json")
            if (token.isNotBlank() && !original.url.encodedPath.equals("/health", ignoreCase = true)) {
                builder.header("Authorization", "Bearer $token")
            }
            chain.proceed(builder.build())
        }

        val client = OkHttpClient.Builder()
            .connectTimeout(5, TimeUnit.SECONDS)
            .readTimeout(8, TimeUnit.SECONDS)
            .writeTimeout(8, TimeUnit.SECONDS)
            .addInterceptor(authInterceptor)
            .addInterceptor(loggingInterceptor)
            .build()

        return Retrofit.Builder()
            .baseUrl(toRetrofitBaseUrl(branchBaseUrl))
            .client(client)
            .addConverterFactory(MoshiConverterFactory.create(moshi))
            .build()
            .create(BranchApi::class.java)
    }
}
