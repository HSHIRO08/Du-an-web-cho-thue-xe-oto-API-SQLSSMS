# =============================================
# PowerShell Script to Create Database
# =============================================

param(
    [string]$ServerName = ".",
    [string]$DatabaseName = "ChothuexeotoDB",
    [string]$SqlScriptPath = ".\Database\CreateDatabase.sql"
)

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  T?o Database: $DatabaseName" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Check if SQL Server module is installed
Write-Host "Ki?m tra SQL Server PowerShell Module..." -ForegroundColor Yellow
if (-not (Get-Module -ListAvailable -Name SqlServer)) {
    Write-Host "Cài ??t SqlServer module..." -ForegroundColor Yellow
    Install-Module -Name SqlServer -Force -AllowClobber -Scope CurrentUser
}

Import-Module SqlServer -ErrorAction SilentlyContinue

# Test SQL Server connection
Write-Host "Ki?m tra k?t n?i SQL Server: $ServerName..." -ForegroundColor Yellow
try {
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = "Server=$ServerName;Database=master;Integrated Security=True;Connection Timeout=10"
    $connection.Open()
    $connection.Close()
    Write-Host "? K?t n?i thành công!" -ForegroundColor Green
} catch {
    Write-Host "? Không th? k?t n?i t?i SQL Server!" -ForegroundColor Red
    Write-Host "L?i: $($_.Exception.Message)" -ForegroundColor Red
    Write-Host ""
    Write-Host "Ki?m tra:" -ForegroundColor Yellow
    Write-Host "  1. SQL Server ?ang ch?y" -ForegroundColor White
    Write-Host "  2. Server name ?úng (hi?n t?i: $ServerName)" -ForegroundColor White
    Write-Host "  3. Windows Authentication ???c b?t" -ForegroundColor White
    exit 1
}

Write-Host ""

# Check if script file exists
if (-not (Test-Path $SqlScriptPath)) {
    Write-Host "? Không tìm thấy file SQL script: $SqlScriptPath" -ForegroundColor Red
    exit 1
}

Write-Host "??c SQL script t?: $SqlScriptPath" -ForegroundColor Yellow

# Execute SQL script
try {
    Write-Host "Đang thực thi SQL script..." -ForegroundColor Yellow
    
    Invoke-Sqlcmd -ServerInstance $ServerName -InputFile $SqlScriptPath -Verbose
    
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "  ? TẠO DATABASE THÀNH CÔNG!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    Write-Host ""
    Write-Host "Database: $DatabaseName" -ForegroundColor White
    Write-Host "Server: $ServerName" -ForegroundColor White
    Write-Host ""
    Write-Host "Tài khoản đăng nhập:" -ForegroundColor Cyan
    Write-Host "  Admin:         admin@chothuexeoto.com / Admin@123" -ForegroundColor White
    Write-Host "  Nhà Cung C?p:  nhacungcap@example.com / Ncc@123" -ForegroundColor White
    Write-Host "  Khách Hàng:    khachhang@example.com / Kh@123" -ForegroundColor White
    Write-Host ""
    
    # Verify database creation
    Write-Host "Ki?m tra database..." -ForegroundColor Yellow
    $query = @"
USE $DatabaseName;
SELECT 
    (SELECT COUNT(*) FROM NguoiDung) as TotalUsers,
    (SELECT COUNT(*) FROM Xe) as TotalCars,
    (SELECT COUNT(*) FROM KhachHang) as TotalCustomers;
"@
    
    $result = Invoke-Sqlcmd -ServerInstance $ServerName -Query $query
    
    Write-Host "  - Người dùng: $($result.TotalUsers)" -ForegroundColor White
    Write-Host "  - Xe: $($result.TotalCars)" -ForegroundColor White
    Write-Host "  - Khách hàng: $($result.TotalCustomers)" -ForegroundColor White
    Write-Host ""
    Write-Host "? Hoàn tất!" -ForegroundColor Green
    
} catch {
    Write-Host ""
    Write-Host "? LỖI KHI TẠO DATABASE!" -ForegroundColor Red
    Write-Host "Chi tiết lỗi:" -ForegroundColor Yellow
    Write-Host $_.Exception.Message -ForegroundColor Red
    exit 1
}

Write-Host ""
Write-Host "Connection String:" -ForegroundColor Cyan
Write-Host "Data Source=$ServerName;Initial Catalog=$DatabaseName;Integrated Security=True" -ForegroundColor White
Write-Host ""
