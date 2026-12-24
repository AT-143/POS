package com.example.ui.theme

import androidx.compose.foundation.isSystemInDarkTheme
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material3.MaterialTheme
import androidx.compose.material3.Shapes
import androidx.compose.material3.darkColorScheme
import androidx.compose.material3.lightColorScheme
import androidx.compose.runtime.Composable
import androidx.compose.runtime.CompositionLocalProvider
import androidx.compose.runtime.staticCompositionLocalOf
import androidx.compose.ui.graphics.Color
import androidx.compose.ui.unit.dp

data class SemanticColors(
    val connected: Color,
    val connectedContainer: Color,
    val onConnectedContainer: Color,
    val occupied: Color,
    val occupiedContainer: Color,
    val onOccupiedContainer: Color,
    val warning: Color,
    val warningContainer: Color
)

val LocalSemanticColors = staticCompositionLocalOf {
    SemanticColors(
        connected = LeafGreen,
        connectedContainer = LeafGreenContainer,
        onConnectedContainer = OnLeafGreenContainer,
        occupied = BrassSaffron,
        occupiedContainer = BrassSaffronContainer,
        onOccupiedContainer = OnBrassSaffronContainer,
        warning = OfflineAmber,
        warningContainer = OfflineAmberContainer
    )
}

private val LightColorScheme = lightColorScheme(
    primary = SpiceCrimson,
    onPrimary = PureWhite,
    primaryContainer = SpiceCrimsonContainer,
    onPrimaryContainer = OnSpiceCrimsonContainer,
    secondary = BrassSaffron,
    onSecondary = PureWhite,
    secondaryContainer = BrassSaffronContainer,
    onSecondaryContainer = OnBrassSaffronContainer,
    tertiary = LeafGreen,
    onTertiary = PureWhite,
    tertiaryContainer = LeafGreenContainer,
    onTertiaryContainer = OnLeafGreenContainer,
    background = WarmIvory,
    onBackground = EspressoInk,
    surface = PureWhite,
    onSurface = EspressoInk,
    surfaceVariant = WarmSurface,
    onSurfaceVariant = EspressoMuted,
    surfaceContainerLowest = PureWhite,
    surfaceContainerLow = WarmIvory,
    surfaceContainer = WarmSurface,
    surfaceContainerHigh = WarmSurfaceHigh,
    surfaceContainerHighest = WarmOutlineVariant,
    outline = WarmOutline,
    outlineVariant = WarmOutlineVariant,
    error = AlertRed,
    onError = PureWhite,
    errorContainer = AlertRedContainer,
    onErrorContainer = OnAlertRedContainer
)

private val DarkColorScheme = darkColorScheme(
    primary = DarkCrimsonPrimary,
    onPrimary = DarkCrimsonOnPrimary,
    primaryContainer = DarkCrimsonContainer,
    onPrimaryContainer = DarkInk,
    secondary = DarkSaffronSecondary,
    onSecondary = Color(0xFF3E2400),
    secondaryContainer = DarkSaffronContainer,
    onSecondaryContainer = Color(0xFFFFDDB0),
    tertiary = DarkLeafGreen,
    onTertiary = Color(0xFF00381C),
    tertiaryContainer = DarkLeafContainer,
    onTertiaryContainer = Color(0xFFB3F2C8),
    background = DarkCanvas,
    onBackground = DarkInk,
    surface = DarkSurface,
    onSurface = DarkInk,
    surfaceVariant = DarkSurfaceHigh,
    onSurfaceVariant = DarkMuted,
    surfaceContainerLowest = DarkCanvas,
    surfaceContainerLow = DarkSurface,
    surfaceContainer = DarkSurfaceHigh,
    surfaceContainerHigh = DarkSurfaceHighest,
    surfaceContainerHighest = Color(0xFF473933),
    outline = DarkOutline,
    outlineVariant = Color(0xFF3E312B),
    error = Color(0xFFFFB4AB),
    onError = Color(0xFF690005),
    errorContainer = Color(0xFF93000A),
    onErrorContainer = Color(0xFFFFDAD6)
)

val AppShapes = Shapes(
    small = RoundedCornerShape(10.dp),
    medium = RoundedCornerShape(16.dp),
    large = RoundedCornerShape(22.dp),
    extraLarge = RoundedCornerShape(28.dp)
)

@Composable
fun ChittibabuWaiterTheme(
    darkTheme: Boolean = isSystemInDarkTheme(),
    content: @Composable () -> Unit
) {
    val colorScheme = if (darkTheme) DarkColorScheme else LightColorScheme
    val semanticColors = if (darkTheme) {
        SemanticColors(
            connected = DarkLeafGreen,
            connectedContainer = DarkLeafContainer,
            onConnectedContainer = Color(0xFFB3F2C8),
            occupied = DarkSaffronSecondary,
            occupiedContainer = DarkSaffronContainer,
            onOccupiedContainer = Color(0xFFFFDDB0),
            warning = Color(0xFFFFC169),
            warningContainer = Color(0xFF4B3008)
        )
    } else {
        SemanticColors(
            connected = LeafGreen,
            connectedContainer = LeafGreenContainer,
            onConnectedContainer = OnLeafGreenContainer,
            occupied = BrassSaffron,
            occupiedContainer = BrassSaffronContainer,
            onOccupiedContainer = OnBrassSaffronContainer,
            warning = OfflineAmber,
            warningContainer = OfflineAmberContainer
        )
    }

    CompositionLocalProvider(LocalSemanticColors provides semanticColors) {
        MaterialTheme(
            colorScheme = colorScheme,
            typography = AppTypography,
            shapes = AppShapes,
            content = content
        )
    }
}
