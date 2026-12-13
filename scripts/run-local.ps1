$ErrorActionPreference = "Stop"

$kcDir = "C:\Tools\keycloak-26.1.0"
$apiProject = "$PSScriptRoot\..\src\ArpaBackendChallenge.Api"

# ---------------------------------------------------------------------------
# 1. Verify prerequisites (setup scripts must have been executed once)
# ---------------------------------------------------------------------------
if (-not (Test-Path "$kcDir\bin\kc.bat")) {
    throw "Keycloak not found at $kcDir. Please run '.\scripts\setup-keycloak.ps1' first."
}

# ---------------------------------------------------------------------------
# 2. Ensure PostgreSQL Windows service is running
# ---------------------------------------------------------------------------
Write-Host "=== 1. Starting PostgreSQL service ===" -ForegroundColor Cyan
$pgService = Get-Service -Name "postgresql-x64-17" -ErrorAction SilentlyContinue
if ($null -eq $pgService) {
    throw "PostgreSQL service 'postgresql-x64-17' not found. Please run '.\scripts\setup-postgres.ps1' first."
}
if ($pgService.Status -ne "Running") {
    Start-Service "postgresql-x64-17"
    Write-Host "PostgreSQL service started." -ForegroundColor Green
} else {
    Write-Host "PostgreSQL service is already running." -ForegroundColor Green
}

# ---------------------------------------------------------------------------
# 3. Start Keycloak in background and wait until port 8080 is ready
# ---------------------------------------------------------------------------
Write-Host "`n=== 2. Starting Keycloak in background (http://localhost:8080) ===" -ForegroundColor Cyan
$env:KC_BOOTSTRAP_ADMIN_USERNAME = "admin"
$env:KC_BOOTSTRAP_ADMIN_PASSWORD = "admin"

$kcProcess = Start-Process -FilePath "$kcDir\bin\kc.bat" `
    -ArgumentList "start-dev --import-realm" `
    -PassThru `
    -WindowStyle Minimized

Write-Host "Waiting for Keycloak to become ready on port 8080..." -ForegroundColor Yellow
$maxAttempts = 30
$attempt = 0
$kcReady = $false

while ($attempt -lt $maxAttempts -and -not $kcReady) {
    Start-Sleep -Seconds 2
    $attempt++
    try {
        $response = Invoke-WebRequest -Uri "http://localhost:8080/realms/arpa-realm" -UseBasicParsing -TimeoutSec 2
        if ($response.StatusCode -eq 200) {
            $kcReady = $true
        }
    } catch {
        # Still starting up
    }
}

if (-not $kcReady) {
    Stop-Process -Id $kcProcess.Id -Force -ErrorAction SilentlyContinue
    throw "Keycloak failed to start within 60 seconds."
}
Write-Host "Keycloak is ready and 'arpa-realm' is active!" -ForegroundColor Green

# ---------------------------------------------------------------------------
# 4. Run the .NET 10 API (stops Keycloak automatically on Ctrl+C)
# ---------------------------------------------------------------------------
try {
    Write-Host "`n=== 3. Starting .NET 10 API (Press Ctrl+C to stop both API and Keycloak) ===" -ForegroundColor Cyan
    dotnet run --project $apiProject
}
finally {
    Write-Host "`nStopping Keycloak process..." -ForegroundColor Yellow
    if ($null -ne $kcProcess -and -not $kcProcess.HasExited) {
        Stop-Process -Id $kcProcess.Id -Force -ErrorAction SilentlyContinue
    }
    Write-Host "Local environment stopped." -ForegroundColor Green
}
