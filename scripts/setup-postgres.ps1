param(
    [string]$PostgresSuperuserPassword = "postgres"
)

$ErrorActionPreference = "Stop"

# Refresh the current session's PATH to pick up newly installed tools
$env:Path = [System.Environment]::GetEnvironmentVariable("Path", "Machine") + ";" + [System.Environment]::GetEnvironmentVariable("Path", "User")

# ---------------------------------------------------------------------------
# 1. Verify or install PostgreSQL 17 on Windows via winget
# ---------------------------------------------------------------------------
Write-Host "=== 1. Checking PostgreSQL 17 installation ===" -ForegroundColor Cyan
$pgBin = "C:\Program Files\PostgreSQL\17\bin"

if (-not (Test-Path "$pgBin\psql.exe")) {
    Write-Host "PostgreSQL 17 not found. Installing via winget..." -ForegroundColor Yellow
    winget install -e --id PostgreSQL.PostgreSQL.17 --override "--superpassword $PostgresSuperuserPassword --serverport 5432 --unattendedmodeui minimal --mode unattended"
    
    # Persist PostgreSQL bin directory in the User PATH if not already present
    $userPath = [Environment]::GetEnvironmentVariable("Path", "User")
    if ($userPath -notlike "*$pgBin*") {
        [Environment]::SetEnvironmentVariable("Path", "$userPath;$pgBin", "User")
    }
    $env:Path += ";$pgBin"
    Write-Host "PostgreSQL 17 installed successfully!" -ForegroundColor Green
} else {
    Write-Host "PostgreSQL 17 is already installed at $pgBin." -ForegroundColor Green
}

# ---------------------------------------------------------------------------
# 2. Ensure the PostgreSQL Windows service is running
# ---------------------------------------------------------------------------
Write-Host "`n=== 2. Ensuring PostgreSQL service is running ===" -ForegroundColor Cyan
$service = Get-Service -Name "postgresql-x64-17" -ErrorAction SilentlyContinue
if ($null -ne $service -and $service.Status -ne "Running") {
    Start-Service "postgresql-x64-17"
    Start-Sleep -Seconds 3
}

# ---------------------------------------------------------------------------
# 3. Execute idempotent SQL script to create 'arpa_user' and 'arpadb'
# ---------------------------------------------------------------------------
Write-Host "`n=== 3. Initializing 'arpa_user' role and 'arpadb' database ===" -ForegroundColor Cyan
$env:PGPASSWORD = $PostgresSuperuserPassword
& "$pgBin\psql.exe" -U postgres -f "$PSScriptRoot\init-db.sql"
Remove-Item Env:\PGPASSWORD -ErrorAction SilentlyContinue

Write-Host "`n=== PostgreSQL setup completed successfully! ===" -ForegroundColor Green
