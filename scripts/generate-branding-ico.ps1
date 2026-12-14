param(
    [string]$SourceImage = "C:\Users\anjes\.cursor\projects\e-new-Adi-proj\assets\9fedb6b4-d9b0-41e5-8626-b8110a2562e4-2c04df7b-8684-410b-b9d9-ec015a91cfda.jpg",
    [string]$DestDir = (Join-Path (Split-Path $PSScriptRoot -Parent) "src\RestaurantPOS.Desktop\Assets\Branding")
)

$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Drawing

New-Item -ItemType Directory -Force -Path $DestDir | Out-Null
$jpgDest = Join-Path $DestDir "chittibabu-logo.jpg"
Copy-Item -LiteralPath $SourceImage -Destination $jpgDest -Force

$iconPath = Join-Path $DestDir "chittibabu.ico"
$source = [System.Drawing.Image]::FromFile($jpgDest)
try {
    $resized = New-Object System.Drawing.Bitmap 256, 256
    $graphics = [System.Drawing.Graphics]::FromImage($resized)
  try {
        $graphics.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
        $graphics.DrawImage($source, 0, 0, 256, 256)
    }
    finally {
        $graphics.Dispose()
    }

    $handle = $resized.GetHicon()
    try {
        $icon = [System.Drawing.Icon]::FromHandle($handle)
        $clone = New-Object System.Drawing.Icon($icon, 256, 256)
        $stream = [System.IO.File]::Open($iconPath, [System.IO.FileMode]::Create)
        try {
            $clone.Save($stream)
        }
        finally {
            $stream.Dispose()
        }
        $clone.Dispose()
    }
    finally {
        # Icon handle lifetime is tied to the bitmap for our publish-time asset step.
    }
    $resized.Dispose()
}
finally {
    $source.Dispose()
}

Write-Host "Branding assets: $DestDir"