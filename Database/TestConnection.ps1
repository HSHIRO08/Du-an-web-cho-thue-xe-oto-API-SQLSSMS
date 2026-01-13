# =============================================
# Test Database Connection
# =============================================

$serverName = "."
$databaseName = "ChothuexeotoDB"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Test K?t N?i Database" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

try {
    # Test connection
    $connectionString = "Server=$serverName;Database=$databaseName;Integrated Security=True;Connection Timeout=5"
    $connection = New-Object System.Data.SqlClient.SqlConnection
    $connection.ConnectionString = $connectionString
    
    Write-Host "?ang k?t n?i t?i:" -ForegroundColor Yellow
    Write-Host "  Server: $serverName" -ForegroundColor White
    Write-Host "  Database: $databaseName" -ForegroundColor White
    Write-Host ""
    
    $connection.Open()
    
    Write-Host "? K?t n?i thành công!" -ForegroundColor Green
    Write-Host ""
    
    # Query database info
    $command = $connection.CreateCommand()
    $command.CommandText = @"
SELECT 
    name as TableName,
    (SELECT COUNT(*) FROM sys.columns WHERE object_id = t.object_id) as ColumnCount
FROM sys.tables t
WHERE t.is_ms_shipped = 0
ORDER BY name
"@
    
    $reader = $command.ExecuteReader()
    
    Write-Host "Các b?ng trong database:" -ForegroundColor Cyan
    Write-Host "------------------------" -ForegroundColor Cyan
    
    $tableCount = 0
    while ($reader.Read()) {
        $tableName = $reader["TableName"]
        $columnCount = $reader["ColumnCount"]
        Write-Host "  $tableName ($columnCount columns)" -ForegroundColor White
        $tableCount++
    }
    $reader.Close()
    
    Write-Host ""
    Write-Host "T?ng s? b?ng: $tableCount" -ForegroundColor Green
    Write-Host ""
    
    # Count records
    $command.CommandText = @"
SELECT 
    (SELECT COUNT(*) FROM NguoiDung) as Users,
    (SELECT COUNT(*) FROM KhachHang) as Customers,
    (SELECT COUNT(*) FROM Xe) as Cars,
    (SELECT COUNT(*) FROM DatXe) as Bookings
"@
    
    $reader = $command.ExecuteReader()
    if ($reader.Read()) {
        Write-Host "Th?ng kê d? li?u:" -ForegroundColor Cyan
        Write-Host "  Ng??i dùng:  $($reader['Users'])" -ForegroundColor White
        Write-Host "  Khách hàng:  $($reader['Customers'])" -ForegroundColor White
        Write-Host "  Xe:          $($reader['Cars'])" -ForegroundColor White
        Write-Host "  ??n ??t:     $($reader['Bookings'])" -ForegroundColor White
    }
    $reader.Close()
    
    $connection.Close()
    
    Write-Host ""
    Write-Host "========================================" -ForegroundColor Green
    Write-Host "  ? TEST THÀNH CÔNG!" -ForegroundColor Green
    Write-Host "========================================" -ForegroundColor Green
    
} catch {
    Write-Host ""
    Write-Host "? L?I K?T N?I!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Chi ti?t:" -ForegroundColor Yellow
    Write-Host $_.Exception.Message -ForegroundColor Red
    Write-Host ""
    Write-Host "Ki?m tra:" -ForegroundColor Yellow
    Write-Host "  1. SQL Server ?ang ch?y" -ForegroundColor White
    Write-Host "  2. Database '$databaseName' ?ã ???c t?o" -ForegroundColor White
    Write-Host "  3. Connection string trong Web.config ?úng" -ForegroundColor White
    Write-Host ""
}

Write-Host ""
Read-Host "Nh?n Enter ?? thoát"
