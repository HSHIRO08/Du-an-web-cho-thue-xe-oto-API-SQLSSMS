# H??ng D?n T?o Database ChothuexeotoDB

## Ph??ng Án 1: S? d?ng SQL Script (Khuy?n ngh?)

### B??c 1: M? SQL Server Management Studio (SSMS)
1. K?t n?i t?i SQL Server c?a b?n
2. File > Open > File...
3. Ch?n file `Database/CreateDatabase.sql`

### B??c 2: Ch?y Script
1. Nh?n F5 ho?c Execute ?? ch?y toàn b? script
2. Database `ChothuexeotoDB` s? ???c t?o v?i:
   - 9 b?ng d? li?u
   - Các ràng bu?c và quan h?
   - D? li?u m?u (Admin, Nhà cung c?p, Khách hàng, 5 xe)

### B??c 3: Ki?m tra
```sql
USE ChothuexeotoDB;
GO

-- Ki?m tra các b?ng
SELECT * FROM NguoiDung;
SELECT * FROM Xe;
SELECT * FROM KhachHang;
```

---

## Ph??ng Án 2: S? d?ng Entity Framework Migrations

### B??c 1: M? Package Manager Console
1. Trong Visual Studio, vào: Tools > NuGet Package Manager > Package Manager Console

### B??c 2: Ch?y các l?nh Migration
```powershell
# Enable migrations (n?u ch?a enable)
Enable-Migrations

# Add migration
Add-Migration InitialCreate

# Update database
Update-Database -Verbose
```

### N?u g?p l?i, th?:
```powershell
# Force update
Update-Database -Force

# Ho?c t?o l?i t? ??u
Update-Database -TargetMigration:0
Update-Database
```

---

## Ph??ng Án 3: S? d?ng .NET CLI

### Trong Terminal/Command Prompt:
```bash
# Di chuy?n ??n th? m?c project
cd C:\Users\mainh\source\repos\Webchothuexeoto

# Cài ??t EF tools (n?u ch?a có)
dotnet tool install --global dotnet-ef

# Add migration
dotnet ef migrations add InitialCreate

# Update database
dotnet ef database update
```

---

## C?u Trúc Database

### Các B?ng Chính:
1. **NguoiDung** - Qu?n lý user (Admin, NCC, KH)
2. **KhachHang** - Thông tin chi ti?t khách hàng
3. **Xe** - Danh sách xe cho thuê
4. **DatXe** - ??n ??t xe
5. **ThanhToan** - Giao d?ch thanh toán
6. **HoaDon** - Hóa ??n
7. **LichSuThue** - L?ch s? thuê xe và ?ánh giá
8. **ChatMessage** - Tin nh?n chatbot
9. **HoTroKhachHang** - Yêu c?u h? tr?

---

## D? Li?u M?u

### Tài kho?n ??ng nh?p:

| Vai trò | Email | M?t kh?u |
|---------|-------|----------|
| **Admin** | admin@chothuexeoto.com | Admin@123 |
| **Nhà Cung C?p** | nhacungcap@example.com | Ncc@123 |
| **Khách Hàng** | khachhang@example.com | Kh@123 |

### Xe m?u:
- Toyota Vios 2023 - 500,000?/ngày
- Honda CR-V 2023 - 900,000?/ngày
- Ford Ranger 2023 - 1,200,000?/ngày
- Mazda CX-5 2023 - 800,000?/ngày
- Hyundai Accent 2023 - 450,000?/ngày

---

## Connection String

??m b?o `Web.config` có connection string ?úng:

```xml
<connectionStrings>
  <add name="ChothuexeotoConnection" 
       connectionString="Data Source=.;Initial Catalog=ChothuexeotoDB;Integrated Security=True" 
       providerName="System.Data.SqlClient" />
</connectionStrings>
```

### N?u dùng SQL Server khác máy:
```xml
connectionString="Data Source=YOUR_SERVER;Initial Catalog=ChothuexeotoDB;User Id=YOUR_USER;Password=YOUR_PASSWORD"
```

---

## X? Lý L?i Th??ng G?p

### L?i: "Cannot open database"
- Ki?m tra SQL Server ?ang ch?y
- Ki?m tra connection string
- Ki?m tra quy?n truy c?p

### L?i: "Login failed for user"
- Thay `Integrated Security=True` b?ng username/password c? th?
- Ho?c c?p quy?n cho Windows Authentication

### L?i Migration
```powershell
# Xóa migrations c?
Remove-Migration

# T?o l?i
Add-Migration InitialCreate
Update-Database
```

---

## Ki?m Tra K?t N?i

T?o file test ?? ki?m tra k?t n?i database:

```csharp
using (var context = new ChothuexeotoDbContext())
{
    var canConnect = context.Database.Exists();
    Console.WriteLine($"Can connect: {canConnect}");
    
    if (canConnect)
    {
        var userCount = context.NguoiDung.Count();
        Console.WriteLine($"Total users: {userCount}");
    }
}
```

---

## Backup Database

### T?o backup:
```sql
BACKUP DATABASE ChothuexeotoDB
TO DISK = 'C:\Backup\ChothuexeotoDB.bak'
WITH FORMAT, INIT, NAME = 'Full Backup of ChothuexeotoDB';
```

### Restore backup:
```sql
RESTORE DATABASE ChothuexeotoDB
FROM DISK = 'C:\Backup\ChothuexeotoDB.bak'
WITH REPLACE;
```

---

## H? Tr?

N?u g?p v?n ??:
1. Ki?m tra SQL Server ?ang ch?y
2. Ki?m tra connection string trong Web.config
3. Ki?m tra quy?n truy c?p database
4. Xem log trong Package Manager Console khi ch?y migrations

**L?u ý**: M?t kh?u trong d? li?u m?u ch?a ???c mã hóa. Trong production, c?n hash password b?ng BCrypt ho?c ASP.NET Identity.
