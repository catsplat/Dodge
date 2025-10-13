# PowerShell script to build and upload Dodge game to itch.io
# Make sure you have built the game in Unity first!

Write-Host "=== Dodge Game - Itch.io Upload Script ===" -ForegroundColor Green
Write-Host ""

# Configuration
$ITCH_USERNAME = Read-Host "Enter your itch.io username"
$PROJECT_NAME = "dodge"
$BUILD_PATH = "Builds\Dodge-Windows"

Write-Host ""
Write-Host "Configuration:" -ForegroundColor Yellow
Write-Host "Username: $ITCH_USERNAME"
Write-Host "Project: $PROJECT_NAME"
Write-Host "Build Path: $BUILD_PATH"
Write-Host ""

# Check if build exists
if (-not (Test-Path $BUILD_PATH)) {
    Write-Host "ERROR: Build not found at $BUILD_PATH" -ForegroundColor Red
    Write-Host ""
    Write-Host "Please build the game in Unity first:" -ForegroundColor Yellow
    Write-Host "1. Open Unity Editor"
    Write-Host "2. Go to File > Build Settings"
    Write-Host "3. Select 'PC, Mac & Linux Standalone'"
    Write-Host "4. Set Target Platform to Windows"
    Write-Host "5. Click Build and select '$BUILD_PATH'"
    Write-Host ""
    Read-Host "Press Enter to exit"
    exit 1
}

Write-Host "Build found! Proceeding with upload..." -ForegroundColor Green
Write-Host ""

# Upload the game
Write-Host "Uploading to itch.io..." -ForegroundColor Cyan
$target = "$ITCH_USERNAME/$PROJECT_NAME" + ":windows"

try {
    butler push $BUILD_PATH $target
    Write-Host ""
    Write-Host "✅ Upload successful!" -ForegroundColor Green
    Write-Host ""
    Write-Host "Your game is now available at:" -ForegroundColor Yellow
    Write-Host "https://$ITCH_USERNAME.itch.io/$PROJECT_NAME" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Next steps:" -ForegroundColor Yellow
    Write-Host "1. Go to your itch.io project page"
    Write-Host "2. Add screenshots and description"
    Write-Host "3. Set tags and pricing"
    Write-Host "4. Publish your game!"
    Write-Host ""
} catch {
    Write-Host "❌ Upload failed!" -ForegroundColor Red
    Write-Host "Error: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host ""
    Write-Host "Troubleshooting:" -ForegroundColor Yellow
    Write-Host "1. Check your itch.io username is correct"
    Write-Host "2. Ensure the project exists on itch.io"
    Write-Host "3. Verify you're logged into Butler"
    Write-Host ""
}

Read-Host "Press Enter to exit"
