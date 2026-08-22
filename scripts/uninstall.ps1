<#
.SYNOPSIS
    Removes the Window Manager PowerToys Command Palette extension.

.EXAMPLE
    ./scripts/uninstall.ps1
#>
$ErrorActionPreference = 'Stop'

$Name = 'BatKiz.WindowManager'
$package = Get-AppxPackage -Name $Name -ErrorAction SilentlyContinue

if (-not $package) {
    Write-Host "Window Manager is not installed (package '$Name' not found)."
    exit 0
}

Write-Host "Removing $Name $($package.Version)..."
Remove-AppxPackage -Package $package
Write-Host 'Window Manager has been removed.' -ForegroundColor Green
