# Fix compile error by disabling EDMX
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  FIX COMPILE ERROR - DISABLE EDMX" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$files = @(
    "Quanlyoto.edmx",
    "Quanlyoto.Context.cs",
    "Quanlyoto.Designer.cs",
    "Quanlyoto.edmx.diagram"
)

Write-Host "Renaming EDMX files to .OLD..." -ForegroundColor Yellow
Write-Host ""

foreach ($file in $files) {
    if (Test-Path $file) {
        $newName = "$file.OLD"
        Write-Host "  $file -> $newName" -ForegroundColor Gray
        Move-Item -Path $file -Destination $newName -Force
    } else {
        Write-Host "  Skipping $file (not found)" -ForegroundColor DarkGray
    }
}

Write-Host ""
Write-Host "Done! EDMX files have been disabled." -ForegroundColor Green
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Cyan
Write-Host "1. Close Visual Studio" -ForegroundColor White
Write-Host "2. Reopen solution" -ForegroundColor White
Write-Host "3. Rebuild (Ctrl + Shift + B)" -ForegroundColor White
Write-Host "4. Run (F5)" -ForegroundColor White
Write-Host ""
Write-Host "To restore EDMX files, rename .OLD files back." -ForegroundColor Yellow
Write-Host ""
pause
