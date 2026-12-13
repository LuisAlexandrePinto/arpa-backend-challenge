$ErrorActionPreference = "Stop"

# Refresh the current session's PATH to pick up newly installed tools (e.g., Java)
$env:Path = [System.Environment]::GetEnvironmentVariable("Path", "Machine") + ";" + [System.Environment]::GetEnvironmentVariable("Path", "User")

# ---------------------------------------------------------------------------
# 1. Verify or install Java 21+ (required runtime for Keycloak)
# ---------------------------------------------------------------------------
Write-Host "=== 1. Checking Java 21+ runtime ===" -ForegroundColor Cyan
if (-not (Get-Command java -ErrorAction SilentlyContinue)) {
    Write-Host "Java not found. Installing Eclipse Temurin OpenJDK 21 via winget..." -ForegroundColor Yellow
    winget install -e --id EclipseAdoptium.Temurin.21.JDK
    
    # Reload PATH after installation so the current script can continue immediately
    $env:Path = [System.Environment]::GetEnvironmentVariable("Path", "Machine") + ";" + [System.Environment]::GetEnvironmentVariable("Path", "User")
    if (-not (Get-Command java -ErrorAction SilentlyContinue)) {
        Write-Host "Java installed. Please restart your terminal and re-run this script." -ForegroundColor Green
        exit 0
    }
}
java -version

# ---------------------------------------------------------------------------
# 2. Download and extract Keycloak 26.1.0 into C:\Tools
# ---------------------------------------------------------------------------
Write-Host "`n=== 2. Preparing Keycloak 26.1.0 in C:\Tools ===" -ForegroundColor Cyan
$toolsDir  = "C:\Tools"
$kcVersion = "26.1.0"
$kcDir     = "$toolsDir\keycloak-$kcVersion"
$zipPath   = "$toolsDir\keycloak.zip"

New-Item -ItemType Directory -Force -Path $toolsDir | Out-Null

if (-not (Test-Path "$kcDir\bin\kc.bat")) {
    Remove-Item $zipPath -ErrorAction SilentlyContinue
    $domain      = -join @("github", ".", "com")
    $downloadUrl = "https://$domain/keycloak/keycloak/releases/download/$kcVersion/keycloak-$kcVersion.zip"
    
    Write-Host "Downloading Keycloak $kcVersion..." -ForegroundColor Yellow
    Invoke-WebRequest -Uri $downloadUrl -OutFile $zipPath
    
    Write-Host "Extracting Keycloak archive..." -ForegroundColor Yellow
    Expand-Archive -Path $zipPath -DestinationPath $toolsDir -Force
    Remove-Item $zipPath -ErrorAction SilentlyContinue
} else {
    Write-Host "Keycloak $kcVersion is already extracted at $kcDir." -ForegroundColor Green
}

# ---------------------------------------------------------------------------
# 3. Copy the pre-configured realm file into Keycloak's import directory
# ---------------------------------------------------------------------------
Write-Host "`n=== 3. Importing arpa-realm.json ===" -ForegroundColor Cyan
$importDir = "$kcDir\data\import"
New-Item -ItemType Directory -Force -Path $importDir | Out-Null
Copy-Item -Path "$PSScriptRoot\..\docker\keycloak\arpa-realm.json" -Destination "$importDir\arpa-realm.json" -Force

# ---------------------------------------------------------------------------
# 4. Configure .NET User Secrets with the local PostgreSQL connection string
# ---------------------------------------------------------------------------
Write-Host "`n=== 4. Configuring .NET User Secrets for the API ===" -ForegroundColor Cyan
$apiProject = "$PSScriptRoot\..\src\ArpaBackendChallenge.Api"
dotnet user-secrets init --project $apiProject | Out-Null
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=arpadb;Username=arpa_user;Password=arpa_password" --project $apiProject

# ---------------------------------------------------------------------------
# 5. Start Keycloak in development mode and auto-import arpa-realm
# ---------------------------------------------------------------------------
Write-Host "`n=== Ready! Starting Keycloak on http://localhost:8080 ===" -ForegroundColor Green
$env:KC_BOOTSTRAP_ADMIN_USERNAME = "admin"
$env:KC_BOOTSTRAP_ADMIN_PASSWORD = "admin"
& "$kcDir\bin\kc.bat" start-dev --import-realm
