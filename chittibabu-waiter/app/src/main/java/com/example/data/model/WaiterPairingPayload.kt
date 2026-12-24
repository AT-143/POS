package com.example.data.model

import com.squareup.moshi.Json
import com.squareup.moshi.JsonClass
import com.squareup.moshi.Moshi
import com.squareup.moshi.kotlin.reflect.KotlinJsonAdapterFactory

@JsonClass(generateAdapter = true)
data class WaiterPairingPayload(
    @Json(name = "version") val version: Int = 1,
    @Json(name = "branchUrl") val branchUrl: String,
    @Json(name = "cloudUrl") val cloudUrl: String,
    @Json(name = "venueName") val venueName: String? = null
)

object WaiterPairingJson {
    private val moshi = Moshi.Builder().add(KotlinJsonAdapterFactory()).build()
    private val adapter = moshi.adapter(WaiterPairingPayload::class.java)

    fun parse(raw: String): WaiterPairingPayload? {
        val trimmed = raw.trim()
        if (trimmed.isEmpty()) return null
        return runCatching { adapter.fromJson(trimmed) }.getOrNull()
    }
}