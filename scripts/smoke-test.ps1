param(
    [string]$BaseUrl = "http://localhost:5041",
    [string]$KeycloakUrl = "http://localhost:8080"
)

$ErrorActionPreference = "Stop"

# ---------------------------------------------------------------------------
# 1. Authenticate against Keycloak and obtain a JWT Bearer token
# ---------------------------------------------------------------------------
Write-Host "=== 1. Obtaining JWT token from Keycloak ($KeycloakUrl) ===" -ForegroundColor Cyan
$token = (Invoke-RestMethod -Uri "$KeycloakUrl/realms/arpa-realm/protocol/openid-connect/token" -Method Post -Body @{
    client_id  = "arpa-api"
    grant_type = "password"
    username   = "admin"
    password   = "admin123"
}).access_token
$headers = @{ Authorization = "Bearer $token" }
Write-Host "Token obtained successfully!" -ForegroundColor Green

# ---------------------------------------------------------------------------
# 2. Create a new ProductType (POST /api/product-types -> 201 Created)
# ---------------------------------------------------------------------------
Write-Host "`n=== 2. Testing POST /api/product-types ===" -ForegroundColor Cyan
$type = Invoke-RestMethod -Uri "$BaseUrl/api/product-types" -Method Post -Headers $headers -ContentType "application/json" -Body '{"displayName":"Fish","codeName":"AtlanticFish"}'
Write-Host "ProductType created -> ID: $($type.id) | Name: $($type.displayName)" -ForegroundColor Green

# ---------------------------------------------------------------------------
# 3. Create a Product linked to the ProductType (POST /api/products -> 201)
# ---------------------------------------------------------------------------
Write-Host "`n=== 3. Testing POST /api/products ===" -ForegroundColor Cyan
$prod = Invoke-RestMethod -Uri "$BaseUrl/api/products" -Method Post -Headers $headers -ContentType "application/json" -Body "{`"displayName`":`"CodFish`",`"codeName`":`"COD-100`",`"price`":35.50,`"description`":`"Salted cod`",`"tags`":[`"food`",`"fish`"],`"productTypeId`":$($type.id)}"
Write-Host "Product created -> ID: $($prod.id) | Type: $($prod.productTypeName)" -ForegroundColor Green

# ---------------------------------------------------------------------------
# 4. Query Products with name filter and pagination (GET /api/products -> 200)
# ---------------------------------------------------------------------------
Write-Host "`n=== 4. Testing GET /api/products (filter + pagination) ===" -ForegroundColor Cyan
$list = Invoke-RestMethod -Uri "$BaseUrl/api/products?name=Cod&pageNumber=1&pageSize=10" -Method Get
Write-Host "Total matching items: $($list.totalCount)" -ForegroundColor Green

# ---------------------------------------------------------------------------
# 5. Update the created Product (PUT /api/products/{id} -> 200 OK)
# ---------------------------------------------------------------------------
Write-Host "`n=== 5. Testing PUT /api/products/$($prod.id) ===" -ForegroundColor Cyan
$updated = Invoke-RestMethod -Uri "$BaseUrl/api/products/$($prod.id)" -Method Put -Headers $headers -ContentType "application/json" -Body "{`"displayName`":`"Premium CodFish`",`"codeName`":`"COD-200`",`"price`":42.00,`"description`":`"Premium salted cod`",`"tags`":[`"food`",`"premium`"],`"productTypeId`":$($type.id)}"
Write-Host "Product updated -> Name: $($updated.displayName) | Price: $($updated.price)" -ForegroundColor Green

# ---------------------------------------------------------------------------
# 6. Verify business rule: deleting a ProductType with Products returns 409
# ---------------------------------------------------------------------------
Write-Host "`n=== 6. Testing 409 Conflict when deleting ProductType with Products ===" -ForegroundColor Cyan
try {
    Invoke-WebRequest -Uri "$BaseUrl/api/product-types/$($type.id)" -Method Delete -Headers $headers | Out-Null
    throw "ERROR: Expected 409 Conflict!"
} catch {
    $statusCode = [int]$_.Exception.Response.StatusCode
    if ($statusCode -eq 409) {
        Write-Host "409 Conflict business rule verified successfully!" -ForegroundColor Green
    } else {
        throw
    }
}

# ---------------------------------------------------------------------------
# 7. Clean up: delete Product first, then ProductType (204 No Content)
# ---------------------------------------------------------------------------
Write-Host "`n=== 7. Testing DELETE /api/products and DELETE /api/product-types ===" -ForegroundColor Cyan
Invoke-RestMethod -Uri "$BaseUrl/api/products/$($prod.id)" -Method Delete -Headers $headers | Out-Null
Invoke-RestMethod -Uri "$BaseUrl/api/product-types/$($type.id)" -Method Delete -Headers $headers | Out-Null
Write-Host "Entities deleted successfully (204 No Content)!" -ForegroundColor Green

Write-Host "`n=== SMOKE TEST COMPLETED SUCCESSFULLY! ===" -ForegroundColor Green
