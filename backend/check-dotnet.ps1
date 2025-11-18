# Quick .NET SDK Checker

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  .NET SDK Installation Checker" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if dotnet command exists
Write-Host "[*] Checking for .NET SDK..." -ForegroundColor Yellow

try {
    $version = dotnet --version 2>&1
    if ($LASTEXITCODE -eq 0 -and $version -match "^\d+\.\d+") {
        Write-Host "[✓] .NET SDK is INSTALLED!" -ForegroundColor Green
        Write-Host "[✓] Version: $version" -ForegroundColor Green
        Write-Host ""
        Write-Host "You can now run: dotnet run" -ForegroundColor Cyan
    } else {
        throw "SDK not found"
    }
} catch {
    Write-Host "[✗] .NET SDK is NOT installed!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Installation Steps:" -ForegroundColor Yellow
    Write-Host "1. Download: https://dotnet.microsoft.com/download/dotnet/8.0" -ForegroundColor Cyan
    Write-Host "2. Run the installer" -ForegroundColor Cyan
    Write-Host "3. Restart PowerShell" -ForegroundColor Cyan
    Write-Host "4. Run this script again" -ForegroundColor Cyan
    Write-Host ""
    Write-Host "Quick Download:" -ForegroundColor Magenta
    Write-Host "https://dotnet.microsoft.com/en-us/download/dotnet/thank-you/sdk-8.0.404-windows-x64-installer" -ForegroundColor Magenta
}

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Read-Host "Press Enter to exit"



