# Install/Update Entity Framework packages
Write-Host "Installing Entity Framework packages..." -ForegroundColor Cyan

# Check if NuGet is available
$nuget = Get-Command nuget -ErrorAction SilentlyContinue
if (-not $nuget) {
    Write-Host "NuGet not found. Please install NuGet CLI or use Package Manager Console in Visual Studio." -ForegroundColor Yellow
    Write-Host ""
    Write-Host "In Visual Studio, open Package Manager Console and run:" -ForegroundColor Yellow
    Write-Host "  Install-Package EntityFramework" -ForegroundColor White
    Write-Host "  Update-Package EntityFramework" -ForegroundColor White
    pause
    exit
}

# Install/Update packages
Write-Host "Updating EntityFramework..." -ForegroundColor Yellow
nuget install EntityFramework -Version 6.5.1 -OutputDirectory packages

Write-Host ""
Write-Host "Done! Please rebuild your solution." -ForegroundColor Green
pause
