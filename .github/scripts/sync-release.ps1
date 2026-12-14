<#
.SYNOPSIS
    VeloDPI GitHub vitrinindeki (README.md, banner.svg, download.svg, docs/index.html)
    sürüm numarası, indirme bağlantıları ve SHA-256 bilgilerini tek komutla senkronize eder.

.EXAMPLE
    .\.github\scripts\sync-release.ps1 -Version 1.6.0
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)]
    [ValidatePattern('^v?\d+\.\d+\.\d+$')]
    [string]$Version
)

$ErrorActionPreference = 'Stop'

$cleanVer = $Version.TrimStart('v', 'V')
$tag = "v$cleanVer"

$repoRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$exePath = Join-Path $repoRoot 'RobloxDPITurbo.exe'

$utf8NoBom = [System.Text.UTF8Encoding]::new($false)

function Update-RegexInFile {
    param(
        [string]$Path,
        [string]$Pattern,
        [string]$Replacement
    )
    if (-not (Test-Path -LiteralPath $Path)) {
        Write-Warning "Dosya bulunamadı, atlanıyor: $Path"
        return
    }
    $content = [System.IO.File]::ReadAllText($Path, $utf8NoBom)
    $updated = [regex]::Replace($content, $Pattern, $Replacement)
    if ($updated -ne $content) {
        [System.IO.File]::WriteAllText($Path, $updated, $utf8NoBom)
        Write-Host "Güncellendi: $Path" -ForegroundColor Green
    } else {
        Write-Host "Değişiklik yok: $Path" -ForegroundColor DarkGray
    }
}

# 1. Sürüm etiketlerini güncelle (vX.Y.Z -> yeni tag)
$targets = @(
    (Join-Path $repoRoot 'README.md'),
    (Join-Path $repoRoot 'README.en.md'),
    (Join-Path $repoRoot 'docs\assets\banner.svg'),
    (Join-Path $repoRoot 'docs\assets\download.svg'),
    (Join-Path $repoRoot 'docs\index.html')
)

foreach ($file in $targets) {
    Update-RegexInFile -Path $file -Pattern 'v\d+\.\d+\.\d+' -Replacement $tag
}

# 2. RobloxDPITurbo.exe varsa boyut ve SHA-256 değerlerini güncelle
if (Test-Path -LiteralPath $exePath) {
    $exeInfo = Get-Item -LiteralPath $exePath
    $byteStr = $exeInfo.Length.ToString('N0', [System.Globalization.CultureInfo]::GetCultureInfo('tr-TR'))
    $sha256 = (Get-FileHash -LiteralPath $exePath -Algorithm SHA256).Hash.ToUpperInvariant()

    Write-Host "Tespit edilen ikili: $byteStr bayt | SHA-256: $sha256" -ForegroundColor Cyan

    # README.md ve README.en.md RELEASE-SHA bloğu
    $readmePath = Join-Path $repoRoot 'README.md'
    $shaBlockTr = @"
<!-- RELEASE-SHA:START -->
- **Sürüm:** ``$tag``
- **Dosya:** ``RobloxDPITurbo.exe`` (``$byteStr`` bayt)
- **SHA-256:** ``$sha256``
<!-- RELEASE-SHA:END -->
"@
    Update-RegexInFile -Path $readmePath -Pattern '(?s)<!-- RELEASE-SHA:START -->.*?<!-- RELEASE-SHA:END -->' -Replacement $shaBlockTr

    $readmeEnPath = Join-Path $repoRoot 'README.en.md'
    $shaBlockEn = @"
<!-- RELEASE-SHA:START -->
- **Version:** ``$tag``
- **Binary:** ``RobloxDPITurbo.exe`` (``$byteStr`` bytes)
- **SHA-256:** ``$sha256``
<!-- RELEASE-SHA:END -->
"@
    Update-RegexInFile -Path $readmeEnPath -Pattern '(?s)<!-- RELEASE-SHA:START -->.*?<!-- RELEASE-SHA:END -->' -Replacement $shaBlockEn

    # docs/index.html boyut ve SHA-256 güncellemesi
    $indexPath = Join-Path $repoRoot 'docs\index.html'
    Update-RegexInFile -Path $indexPath -Pattern '\(\s*v\d+\.\d+\.\d+\s*•\s*[\d\.]+\s*bayt\s*\)' -Replacement "($tag • $byteStr bayt)"
    Update-RegexInFile -Path $indexPath -Pattern '[A-F0-9]{64}' -Replacement $sha256
} else {
    Write-Warning "RobloxDPITurbo.exe bulunamadı; yalnızca sürüm etiketleri güncellendi."
}

Write-Host "`nTamamlandı! Yeni sürüm özelliklerini CHANGELOG.md ve README.md (RELEASE-HIGHLIGHTS) içine eklemeyi unutmayın." -ForegroundColor Yellow
