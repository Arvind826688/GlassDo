# GlassDo Installer Build Script
# This script builds the application and creates the installer

param(
    [switch]$SkipBuild,
    [switch]$SkipPublish,
    [string]$Configuration = "Release",
    [string]$Platform = "x64"
)

$ErrorActionPreference = "Stop"

# Script location
$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $ScriptDir

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  GlassDo Installer Build Script" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check for Inno Setup
$InnoSetupPath = @(
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "${env:ProgramFiles}\Inno Setup 6\ISCC.exe",
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe",
    "C:\Program Files (x86)\Inno Setup 6\ISCC.exe",
    "C:\Program Files\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1

if (-not $InnoSetupPath) {
    Write-Host "ERROR: Inno Setup 6 not found!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please install Inno Setup 6 from:" -ForegroundColor Yellow
    Write-Host "  https://jrsoftware.org/isdl.php" -ForegroundColor White
    Write-Host ""
    exit 1
}

Write-Host "[OK] Found Inno Setup: $InnoSetupPath" -ForegroundColor Green

# Step 1: Clean previous builds
Write-Host ""
Write-Host "Step 1: Cleaning previous builds..." -ForegroundColor Yellow

if (Test-Path "publish\GlassDo-win-x64") {
    Remove-Item -Path "publish\GlassDo-win-x64" -Recurse -Force
    Write-Host "  Cleaned: publish\GlassDo-win-x64" -ForegroundColor Gray
}

if (Test-Path "installer") {
    Remove-Item -Path "installer\*.exe" -Force -ErrorAction SilentlyContinue
    Write-Host "  Cleaned: installer\*.exe" -ForegroundColor Gray
}

# Step 2: Build the application
if (-not $SkipBuild) {
    Write-Host ""
    Write-Host "Step 2: Building application ($Configuration|$Platform)..." -ForegroundColor Yellow
    
    dotnet build -c $Configuration -p:Platform=$Platform
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "ERROR: Build failed!" -ForegroundColor Red
        exit 1
    }
    Write-Host "[OK] Build completed successfully" -ForegroundColor Green
}
else {
    Write-Host ""
    Write-Host "Step 2: Skipping build (--SkipBuild)" -ForegroundColor Gray
}

# Step 3: Publish self-contained application
if (-not $SkipPublish) {
    Write-Host ""
    Write-Host "Step 3: Publishing self-contained application..." -ForegroundColor Yellow
    
    dotnet publish -c $Configuration -p:Platform=$Platform `
        -r win-x64 `
        --self-contained true `
        -o "publish\GlassDo-win-x64"
    
    if ($LASTEXITCODE -ne 0) {
        Write-Host "ERROR: Publish failed!" -ForegroundColor Red
        exit 1
    }
    Write-Host "[OK] Publish completed successfully" -ForegroundColor Green
}
else {
    Write-Host ""
    Write-Host "Step 3: Skipping publish (--SkipPublish)" -ForegroundColor Gray
}

# Verify publish output exists
if (-not (Test-Path "publish\GlassDo-win-x64\GlassDo.exe")) {
    Write-Host "ERROR: Published executable not found!" -ForegroundColor Red
    Write-Host "  Expected: publish\GlassDo-win-x64\GlassDo.exe" -ForegroundColor Gray
    exit 1
}

# Step 4: Create installer output directory
Write-Host ""
Write-Host "Step 4: Preparing installer output directory..." -ForegroundColor Yellow

if (-not (Test-Path "installer")) {
    New-Item -ItemType Directory -Path "installer" | Out-Null
}
Write-Host "[OK] Installer directory ready" -ForegroundColor Green

# Step 5: Build the installer
Write-Host ""
Write-Host "Step 5: Building installer with Inno Setup..." -ForegroundColor Yellow

& $InnoSetupPath "GlassDo.iss"

if ($LASTEXITCODE -ne 0) {
    Write-Host "ERROR: Installer build failed!" -ForegroundColor Red
    exit 1
}

# Find the generated installer
$InstallerFile = Get-ChildItem -Path "installer" -Filter "GlassDoSetup*.exe" | Select-Object -First 1

if ($InstallerFile) {
    $InstallerSize = [math]::Round($InstallerFile.Length / 1MB, 2)
    
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "  BUILD SUCCESSFUL!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Installer created:" -ForegroundColor White
    Write-Host "  $($InstallerFile.FullName)" -ForegroundColor Cyan
    Write-Host "  Size: $InstallerSize MB" -ForegroundColor Gray
    Write-Host ""
}
else {
    Write-Host "WARNING: Installer file not found in output directory" -ForegroundColor Yellow
}
