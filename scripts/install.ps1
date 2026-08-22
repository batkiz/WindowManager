<#
.SYNOPSIS
    Installs the Window Manager extension for PowerToys Command Palette.

.DESCRIPTION
    Downloads the latest (or a pinned) MSIX release from GitHub and installs
    it with Add-AppxPackage. A local MSIX can be installed with -PackagePath.
    The package is not signed, so Windows Developer Mode must be enabled for
    sideloading. The script tries to turn that setting on when it can, and
    otherwise explains how to do it manually.

.PARAMETER Version
    Release tag to install, e.g. v0.7.1. Empty means the latest release.

.PARAMETER Arch
    Architecture to download: auto, x64 or arm64. Auto matches the OS.

.PARAMETER PackagePath
    Path to a local .msix file. When set, nothing is downloaded.

.EXAMPLE
    ./scripts/install.ps1

.EXAMPLE
    ./scripts/install.ps1 -Version v0.7.1

.EXAMPLE
    ./scripts/install.ps1 -PackagePath .\WindowManager_0.7.1_x64.msix
#>
[CmdletBinding()]
param(
    [string]$Repository = 'batkiz/WindowManager',
    [string]$Version = '',
    [ValidateSet('auto', 'x64', 'arm64')]
    [string]$Arch = 'auto',
    [string]$PackagePath = ''
)

$ErrorActionPreference = 'Stop'
$PackageName = 'BatKiz.WindowManager'
$ApiHeaders = @{ 'User-Agent' = 'WindowManager-install-script' }

function Resolve-Architecture {
    if ($Arch -ne 'auto') {
        return $Arch
    }

    if ($env:PROCESSOR_ARCHITECTURE -eq 'ARM64') {
        return 'arm64'
    }

    return 'x64'
}

function Test-DeveloperMode {
    $key = 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\AppModelUnlock'
    if (-not (Test-Path $key)) {
        return $false
    }

    $value = (Get-ItemProperty -Path $key -Name 'AllowDevelopmentWithoutDevLicense' -ErrorAction SilentlyContinue).AllowDevelopmentWithoutDevLicense
    return $value -eq 1
}

function Enable-DeveloperMode {
    if (Test-DeveloperMode) {
        Write-Host 'Developer Mode is already enabled.'
        return
    }

    $identity = [Security.Principal.WindowsIdentity]::GetCurrent()
    $principal = [Security.Principal.WindowsPrincipal]::new($identity)
    if (-not $principal.IsInRole([Security.Principal.WindowsBuiltInRole] 'Administrator')) {
        Write-Warning 'Developer Mode is off and this shell is not elevated. Enable it in Settings > Privacy & security > For developers, then re-run this script.'
        return
    }

    $key = 'HKLM:\SOFTWARE\Microsoft\Windows\CurrentVersion\AppModelUnlock'
    New-Item -Path $key -Force | Out-Null
    Set-ItemProperty -Path $key -Name 'AllowDevelopmentWithoutDevLicense' -Value 1
    Write-Host 'Developer Mode enabled.' -ForegroundColor Green
}

function Get-ReleaseAsset {
    param([string]$ForArchitecture)

    $uri = if ($Version) {
        "https://api.github.com/repos/$Repository/releases/tags/$Version"
    }
    else {
        "https://api.github.com/repos/$Repository/releases/latest"
    }

    $release = Invoke-RestMethod -Uri $uri -Headers $ApiHeaders
    $asset = $release.assets | Where-Object { $_.name -like "*win-$ForArchitecture.msix" } | Select-Object -First 1
    if (-not $asset) {
        $names = ($release.assets | ForEach-Object name) -join ', '
        throw "No 'win-$ForArchitecture.msix' asset in release '$($release.tag_name)'. Published assets: $names"
    }

    return $asset
}

function Install-PackageFile {
    param([string]$SourcePath)

    try {
        Add-AppxPackage -Path $SourcePath
    }
    catch {
        throw "Installation failed: $($_.Exception.Message) Try enabling Developer Mode first."
    }
}

$targetArchitecture = Resolve-Architecture
Write-Host "Target architecture: $targetArchitecture"

Enable-DeveloperMode

if (-not [string]::IsNullOrWhiteSpace($PackagePath)) {
    $msixPath = (Resolve-Path $PackagePath).Path
}
else {
    $asset = Get-ReleaseAsset -ForArchitecture $targetArchitecture
    Write-Host "Downloading $($asset.name) ($([math]::Round($asset.size / 1MB, 1)) MB)..."
    $msixPath = Join-Path ([IO.Path]::GetTempPath()) $asset.name
    Invoke-WebRequest -Uri $asset.browser_download_url -OutFile $msixPath -Headers $ApiHeaders
}

Write-Host "Installing: $msixPath"
Install-PackageFile -SourcePath $msixPath

if (Get-AppxPackage -Name $PackageName) {
    Write-Host "Window Manager is installed. Open PowerToys Command Palette and run 'Window Manager' commands (Restart Command Palette if needed)." -ForegroundColor Green
}
else {
    Write-Error "The package was not detected after install. Check the AppxPackage list."
}
