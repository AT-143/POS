package com.example.util

import java.text.NumberFormat
import java.text.SimpleDateFormat
import java.util.Date
import java.util.Locale
import java.util.TimeZone
import kotlin.math.abs

object Formatters {
    private val indianLocale = Locale("en", "IN")

    fun inr(amount: Double): String {
        val formatter = NumberFormat.getCurrencyInstance(indianLocale)
        val isWhole = abs(amount - amount.toLong()) < 0.005
        formatter.maximumFractionDigits = if (isWhole) 0 else 2
        formatter.minimumFractionDigits = if (isWhole) 0 else 2
        return formatter.format(amount)
    }

    fun shortClock(millis: Long): String {
        val sdf = SimpleDateFormat("HH:mm:ss", Locale.US)
        return sdf.format(Date(millis))
    }

    fun relativeUpdated(isoUtc: String?): String? {
        if (isoUtc.isNullOrBlank()) return null
        val patterns = listOf(
            "yyyy-MM-dd'T'HH:mm:ss.SSSSSSS'Z'",
            "yyyy-MM-dd'T'HH:mm:ss.SSS'Z'",
            "yyyy-MM-dd'T'HH:mm:ss'Z'",
            "yyyy-MM-dd'T'HH:mm:ss"
        )
        val parsedDate = patterns.firstNotNullOfOrNull { pattern ->
            runCatching {
                SimpleDateFormat(pattern, Locale.US).apply {
                    timeZone = TimeZone.getTimeZone("UTC")
                }.parse(isoUtc)
            }.getOrNull()
        } ?: return null

        val diffSec = ((System.currentTimeMillis() - parsedDate.time) / 1000L).coerceAtLeast(0L)
        return when {
            diffSec < 10 -> "Just now"
            diffSec < 60 -> "${diffSec}s ago"
            diffSec < 3600 -> "${diffSec / 60}m ago"
            else -> SimpleDateFormat("h:mm a", Locale.US).format(parsedDate)
        }
    }
}
