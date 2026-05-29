# ============================================================
# seed-data.ps1  —  Add flowers + items to DB, grant to user
# Usage: .\seed-data.ps1 -Account "admin@email.com" -Password "yourpw" -TargetUserId "uuid-of-player"
# ============================================================
param(
    [string]$BaseUrl      = "http://localhost:5226",
    [string]$Account      = "",
    [string]$Password     = "",
    [string]$TargetUserId = ""
)

if (-not $Account)      { $Account      = Read-Host "SuperAdmin account (email or username)" }
if (-not $Password)     { $Password     = Read-Host "Password" }
if (-not $TargetUserId) { $TargetUserId = Read-Host "Target player UserId (UUID)" }

$headers = @{ "Content-Type" = "application/json" }

# ── 1. Login ──────────────────────────────────────────────
Write-Host "`n[1/4] Logging in..." -ForegroundColor Cyan
$loginBody = @{ account = $Account; password = $Password } | ConvertTo-Json
$loginRes  = Invoke-RestMethod "$BaseUrl/api/auth/login" -Method Post -Headers $headers -Body $loginBody
$token     = $loginRes.data.accessToken
if (-not $token) { Write-Error "Login failed"; exit 1 }
$authHeaders = @{ "Content-Type" = "application/json"; "Authorization" = "Bearer $token" }
Write-Host "  OK — token acquired" -ForegroundColor Green

# ── 2. Fetch existing flower templates (avoid duplicates) ─
Write-Host "`n[2/4] Fetching existing flower templates..." -ForegroundColor Cyan
$existingTemplates = Invoke-RestMethod "$BaseUrl/api/flowertemplates" -Method Get -Headers $authHeaders
$existingFlowerNames = $existingTemplates.data | ForEach-Object { $_.name.ToLower() }

# 13 variant flowers reusing existing assets (asset folder in comment)
$flowers = @(
    @{ name="golden_rose";          basePrice=200; imageUrl="" },  # → rose
    @{ name="blue_lotus";           basePrice=180; imageUrl="" },  # → lotus
    @{ name="rainbow_tulip";        basePrice=190; imageUrl="" },  # → tulip
    @{ name="midnight_periwinkle";  basePrice=170; imageUrl="" },  # → periwinkle
    @{ name="crimson_anthurium";    basePrice=210; imageUrl="" },  # → anthurium
    @{ name="sunset_sunflower";     basePrice=195; imageUrl="" },  # → sun_flower
    @{ name="violet_bellflower";    basePrice=175; imageUrl="" },  # → purple_bellflower
    @{ name="moonlit_rose";         basePrice=250; imageUrl="" },  # → rose
    @{ name="crystal_lotus";        basePrice=240; imageUrl="" },  # → lotus
    @{ name="fire_tulip";           basePrice=230; imageUrl="" },  # → tulip
    @{ name="silver_anthurium";     basePrice=260; imageUrl="" },  # → anthurium
    @{ name="jade_periwinkle";      basePrice=220; imageUrl="" },  # → periwinkle
    @{ name="star_sunflower";       basePrice=280; imageUrl="" }   # → sun_flower
)

$addedFlowers = 0
$skippedFlowers = 0
foreach ($f in $flowers) {
    if ($existingFlowerNames -contains $f.name) {
        $skippedFlowers++
        continue
    }
    $body = $f | ConvertTo-Json
    try {
        Invoke-RestMethod "$BaseUrl/api/flowertemplates" -Method Post -Headers $authHeaders -Body $body | Out-Null
        $addedFlowers++
    } catch {
        Write-Warning "  Failed to add flower '$($f.name)': $_"
    }
}
Write-Host "  Flowers: +$addedFlowers added, $skippedFlowers skipped (already exist)" -ForegroundColor Green

# ── 3. Fetch existing items (avoid duplicates) ────────────
Write-Host "`n[3/4] Fetching existing items..." -ForegroundColor Cyan
$existingItems = Invoke-RestMethod "$BaseUrl/api/items" -Method Get -Headers $authHeaders
$existingItemNames = $existingItems.data | ForEach-Object { $_.name.ToLower() }

# ItemType: 0=WATER, 1=FERTILIZER, 2=PESTICIDE
$items = @(
    # WATER
    @{ name="Basic Watering Can";     price=30;   imageUrl=""; cooldownTime=4200; type=0; receivedExp=15 },
    @{ name="Premium Watering Can";   price=120;  imageUrl=""; cooldownTime=2700; type=0; receivedExp=30 },
    @{ name="Enchanted Watering Can"; price=350;  imageUrl=""; cooldownTime=1200; type=0; receivedExp=60 },
    @{ name="Golden Watering Can";    price=500;  imageUrl=""; cooldownTime=900;  type=0; receivedExp=80 },
    @{ name="Legendary Watering Can"; price=1000; imageUrl=""; cooldownTime=600;  type=0; receivedExp=100 },
    # FERTILIZER
    @{ name="Basic Fertilizer";       price=50;   imageUrl=""; cooldownTime=8400; type=1; receivedExp=35 },
    @{ name="Premium Fertilizer";     price=180;  imageUrl=""; cooldownTime=5400; type=1; receivedExp=70 },
    @{ name="Enchanted Fertilizer";   price=480;  imageUrl=""; cooldownTime=2400; type=1; receivedExp=120 },
    @{ name="Golden Fertilizer";      price=700;  imageUrl=""; cooldownTime=1800; type=1; receivedExp=150 },
    @{ name="Legendary Fertilizer";   price=1500; imageUrl=""; cooldownTime=1200; type=1; receivedExp=200 },
    # PESTICIDE
    @{ name="Basic Pesticide";        price=50;   imageUrl=""; cooldownTime=8400; type=2; receivedExp=35 },
    @{ name="Premium Pesticide";      price=180;  imageUrl=""; cooldownTime=5400; type=2; receivedExp=70 },
    @{ name="Enchanted Pesticide";    price=480;  imageUrl=""; cooldownTime=2400; type=2; receivedExp=120 },
    @{ name="Legendary Pesticide";    price=1500; imageUrl=""; cooldownTime=1200; type=2; receivedExp=200 }
)

$addedItems = 0
$skippedItems = 0
foreach ($i in $items) {
    if ($existingItemNames -contains $i.name.ToLower()) {
        $skippedItems++
        continue
    }
    $body = $i | ConvertTo-Json
    try {
        Invoke-RestMethod "$BaseUrl/api/items" -Method Post -Headers $authHeaders -Body $body | Out-Null
        $addedItems++
    } catch {
        Write-Warning "  Failed to add item '$($i.name)': $_"
    }
}
Write-Host "  Items: +$addedItems added, $skippedItems skipped (already exist)" -ForegroundColor Green

# ── 4. Grant ALL flowers + items to target user ───────────
Write-Host "`n[4/4] Granting all flowers + items to user $TargetUserId ..." -ForegroundColor Cyan

# Reload after additions
$allTemplates = (Invoke-RestMethod "$BaseUrl/api/flowertemplates" -Method Get -Headers $authHeaders).data
$allItems     = (Invoke-RestMethod "$BaseUrl/api/items"           -Method Get -Headers $authHeaders).data

$granted = 0; $failed = 0
foreach ($t in $allTemplates) {
    $body = @{ targetUserId=$TargetUserId; flowerTemplateId=$t.id; quantity=5 } | ConvertTo-Json
    try {
        Invoke-RestMethod "$BaseUrl/api/admin/inventory/grant" -Method Post -Headers $authHeaders -Body $body | Out-Null
        $granted++
    } catch { $failed++ }
}
foreach ($item in $allItems) {
    $body = @{ targetUserId=$TargetUserId; itemId=$item.id; quantity=10 } | ConvertTo-Json
    try {
        Invoke-RestMethod "$BaseUrl/api/admin/inventory/grant" -Method Post -Headers $authHeaders -Body $body | Out-Null
        $granted++
    } catch { $failed++ }
}

Write-Host "  Granted: $granted entries, failed: $failed" -ForegroundColor Green
Write-Host "`nDone! Open inventory in Godot to verify." -ForegroundColor Yellow
