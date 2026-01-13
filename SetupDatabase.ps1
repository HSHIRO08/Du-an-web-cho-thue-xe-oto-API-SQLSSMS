# =============================================
# Create Database using Entity Framework
# =============================================

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Create Database with Entity Framework" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

Write-Host "This script will help you create the database using Entity Framework." -ForegroundColor Yellow
Write-Host ""
Write-Host "Please follow these steps in Visual Studio:" -ForegroundColor Cyan
Write-Host ""
Write-Host "1. Open Package Manager Console:" -ForegroundColor White
Write-Host "   Tools > NuGet Package Manager > Package Manager Console" -ForegroundColor Gray
Write-Host ""
Write-Host "2. Run these commands:" -ForegroundColor White
Write-Host "   Enable-Migrations" -ForegroundColor Green
Write-Host "   Add-Migration InitialCreate" -ForegroundColor Green
Write-Host "   Update-Database -Verbose" -ForegroundColor Green
Write-Host ""
Write-Host "OR if you already have the database SQL script:" -ForegroundColor White
Write-Host "   Run: Database\RunCreateDatabase.bat" -ForegroundColor Green
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Ask user which method they want
$choice = Read-Host "Do you want to run the SQL script now? (Y/N)"

if ($choice -eq "Y" -or $choice -eq "y") {
    Write-Host ""
    Write-Host "Running SQL script..." -ForegroundColor Yellow
    
    $scriptPath = Join-Path $PSScriptRoot "Database\RunCreateDatabase.bat"
    
    if (Test-Path $scriptPath) {
        & $scriptPath
    } else {
        Write-Host "Script not found: $scriptPath" -ForegroundColor Red
        Write-Host "Please run manually: Database\RunCreateDatabase.bat" -ForegroundColor Yellow
    }
} else {
    Write-Host "Please run the commands in Package Manager Console as shown above." -ForegroundColor Yellow
}

Write-Host ""
pause
