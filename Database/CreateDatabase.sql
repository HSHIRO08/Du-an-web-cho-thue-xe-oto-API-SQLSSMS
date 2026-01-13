-- =============================================
-- Script to Create Database: ChothuexeotoDB
-- For: Web Cho Thuê Xe Ô Tô
-- =============================================

USE master;
GO

-- Drop database if exists
IF EXISTS (SELECT name FROM sys.databases WHERE name = N'ChothuexeotoDB')
BEGIN
    ALTER DATABASE ChothuexeotoDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ChothuexeotoDB;
END
GO

-- Create new database
CREATE DATABASE ChothuexeotoDB;
GO

USE ChothuexeotoDB;
GO

-- =============================================
-- Table: NguoiDung (Users)
-- =============================================
CREATE TABLE [dbo].[NguoiDung] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [HoTen] NVARCHAR(100) NOT NULL,
    [Email] NVARCHAR(100) NOT NULL UNIQUE,
    [MatKhau] NVARCHAR(100) NOT NULL,
    [SoDienThoai] NVARCHAR(20) NULL,
    [DiaChi] NVARCHAR(500) NULL,
    [VaiTro] NVARCHAR(20) NOT NULL, -- Admin, NhaCungCap, KhachHang
    [NgayTao] DATETIME NOT NULL DEFAULT GETDATE(),
    [TrangThai] BIT NOT NULL DEFAULT 1
);
GO

CREATE INDEX IX_NguoiDung_Email ON [dbo].[NguoiDung]([Email]);
CREATE INDEX IX_NguoiDung_VaiTro ON [dbo].[NguoiDung]([VaiTro]);
GO

-- =============================================
-- Table: KhachHang (Customers)
-- =============================================
CREATE TABLE [dbo].[KhachHang] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [NguoiDungId] INT NOT NULL,
    [CMND] NVARCHAR(50) NULL,
    [BangLai] NVARCHAR(50) NULL,
    [NgaySinh] DATETIME NULL,
    [GioiTinh] NVARCHAR(10) NULL,
    [DiaChiChiTiet] NVARCHAR(500) NULL,
    [DaXacThuc] BIT NOT NULL DEFAULT 0,
    [NgayDangKy] DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_KhachHang_NguoiDung FOREIGN KEY ([NguoiDungId]) 
        REFERENCES [dbo].[NguoiDung]([Id])
);
GO

CREATE INDEX IX_KhachHang_NguoiDungId ON [dbo].[KhachHang]([NguoiDungId]);
GO

-- =============================================
-- Table: Xe (Cars)
-- =============================================
CREATE TABLE [dbo].[Xe] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [NhaCungCapId] INT NOT NULL,
    [TenXe] NVARCHAR(100) NOT NULL,
    [BienSoXe] NVARCHAR(50) NULL,
    [HangXe] NVARCHAR(50) NULL,
    [MauXe] NVARCHAR(50) NULL,
    [NamSanXuat] INT NOT NULL,
    [SoChoNgoi] INT NOT NULL,
    [LoaiXe] NVARCHAR(50) NULL, -- Sedan, SUV, Pickup, etc.
    [GiaThueTheoNgay] DECIMAL(18,2) NOT NULL,
    [MoTa] NVARCHAR(1000) NULL,
    [HinhAnh] NVARCHAR(500) NULL,
    [TrangThai] NVARCHAR(50) NOT NULL DEFAULT 'Available', -- Available, Rented, Maintenance
    [NgayTao] DATETIME NOT NULL DEFAULT GETDATE(),
    [NgayCapNhat] DATETIME NULL,
    CONSTRAINT FK_Xe_NhaCungCap FOREIGN KEY ([NhaCungCapId]) 
        REFERENCES [dbo].[NguoiDung]([Id])
);
GO

CREATE INDEX IX_Xe_NhaCungCapId ON [dbo].[Xe]([NhaCungCapId]);
CREATE INDEX IX_Xe_TrangThai ON [dbo].[Xe]([TrangThai]);
CREATE INDEX IX_Xe_LoaiXe ON [dbo].[Xe]([LoaiXe]);
GO

-- =============================================
-- Table: DatXe (Bookings)
-- =============================================
CREATE TABLE [dbo].[DatXe] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [KhachHangId] INT NOT NULL,
    [XeId] INT NOT NULL,
    [NgayBatDau] DATETIME NOT NULL,
    [NgayKetThuc] DATETIME NOT NULL,
    [SoNgayThue] INT NOT NULL,
    [GiaTheoNgay] DECIMAL(18,2) NOT NULL,
    [TongTien] DECIMAL(18,2) NOT NULL,
    [DiaDiemNhan] NVARCHAR(500) NULL,
    [DiaDiemTra] NVARCHAR(500) NULL,
    [GhiChu] NVARCHAR(1000) NULL,
    [TrangThai] NVARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Confirmed, InProgress, Completed, Cancelled
    [NgayDat] DATETIME NOT NULL DEFAULT GETDATE(),
    [NgayXacNhan] DATETIME NULL,
    [NgayHoanThanh] DATETIME NULL,
    CONSTRAINT FK_DatXe_KhachHang FOREIGN KEY ([KhachHangId]) 
        REFERENCES [dbo].[KhachHang]([Id]),
    CONSTRAINT FK_DatXe_Xe FOREIGN KEY ([XeId]) 
        REFERENCES [dbo].[Xe]([Id])
);
GO

CREATE INDEX IX_DatXe_KhachHangId ON [dbo].[DatXe]([KhachHangId]);
CREATE INDEX IX_DatXe_XeId ON [dbo].[DatXe]([XeId]);
CREATE INDEX IX_DatXe_TrangThai ON [dbo].[DatXe]([TrangThai]);
CREATE INDEX IX_DatXe_NgayBatDau ON [dbo].[DatXe]([NgayBatDau]);
GO

-- =============================================
-- Table: ThanhToan (Payments)
-- =============================================
CREATE TABLE [dbo].[ThanhToan] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [DatXeId] INT NOT NULL,
    [MaGiaoDich] NVARCHAR(50) NOT NULL UNIQUE,
    [SoTien] DECIMAL(18,2) NOT NULL,
    [PhuongThucThanhToan] NVARCHAR(50) NOT NULL, -- Online, Cash, BankTransfer
    [TrangThai] NVARCHAR(50) NOT NULL DEFAULT 'Pending', -- Pending, Completed, Failed, Refunded
    [NgayThanhToan] DATETIME NOT NULL DEFAULT GETDATE(),
    [NgayXacNhan] DATETIME NULL,
    [GhiChu] NVARCHAR(1000) NULL,
    CONSTRAINT FK_ThanhToan_DatXe FOREIGN KEY ([DatXeId]) 
        REFERENCES [dbo].[DatXe]([Id])
);
GO

CREATE INDEX IX_ThanhToan_DatXeId ON [dbo].[ThanhToan]([DatXeId]);
CREATE INDEX IX_ThanhToan_MaGiaoDich ON [dbo].[ThanhToan]([MaGiaoDich]);
GO

-- =============================================
-- Table: HoaDon (Invoices)
-- =============================================
CREATE TABLE [dbo].[HoaDon] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [DatXeId] INT NOT NULL,
    [MaHoaDon] NVARCHAR(50) NOT NULL UNIQUE,
    [TongTienThue] DECIMAL(18,2) NOT NULL,
    [PhiDichVu] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [GiamGia] DECIMAL(18,2) NOT NULL DEFAULT 0,
    [TongThanhToan] DECIMAL(18,2) NOT NULL,
    [NgayTao] DATETIME NOT NULL DEFAULT GETDATE(),
    [TrangThai] NVARCHAR(50) NOT NULL DEFAULT 'Draft', -- Draft, Issued, Paid, Cancelled
    [GhiChu] NVARCHAR(1000) NULL,
    CONSTRAINT FK_HoaDon_DatXe FOREIGN KEY ([DatXeId]) 
        REFERENCES [dbo].[DatXe]([Id])
);
GO

CREATE INDEX IX_HoaDon_DatXeId ON [dbo].[HoaDon]([DatXeId]);
CREATE INDEX IX_HoaDon_MaHoaDon ON [dbo].[HoaDon]([MaHoaDon]);
GO

-- =============================================
-- Table: LichSuThue (Rental History)
-- =============================================
CREATE TABLE [dbo].[LichSuThue] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [XeId] INT NOT NULL,
    [KhachHangId] INT NOT NULL,
    [DatXeId] INT NOT NULL,
    [NgayNhanXe] DATETIME NOT NULL,
    [NgayTraXe] DATETIME NULL,
    [KmBatDau] INT NOT NULL,
    [KmKetThuc] INT NULL,
    [PhiPhatSinh] DECIMAL(18,2) NULL,
    [GhiChuNhanXe] NVARCHAR(1000) NULL,
    [GhiChuTraXe] NVARCHAR(1000) NULL,
    [TrangThaiXe] NVARCHAR(50) NULL, -- Good, Minor Damage, Major Damage
    [DanhGia] INT NULL CHECK ([DanhGia] >= 1 AND [DanhGia] <= 5),
    [NhanXet] NVARCHAR(1000) NULL,
    CONSTRAINT FK_LichSuThue_Xe FOREIGN KEY ([XeId]) 
        REFERENCES [dbo].[Xe]([Id]),
    CONSTRAINT FK_LichSuThue_KhachHang FOREIGN KEY ([KhachHangId]) 
        REFERENCES [dbo].[KhachHang]([Id]),
    CONSTRAINT FK_LichSuThue_DatXe FOREIGN KEY ([DatXeId]) 
        REFERENCES [dbo].[DatXe]([Id])
);
GO

CREATE INDEX IX_LichSuThue_XeId ON [dbo].[LichSuThue]([XeId]);
CREATE INDEX IX_LichSuThue_KhachHangId ON [dbo].[LichSuThue]([KhachHangId]);
CREATE INDEX IX_LichSuThue_DatXeId ON [dbo].[LichSuThue]([DatXeId]);
GO

-- =============================================
-- Table: ChatMessage (Chat Messages)
-- =============================================
CREATE TABLE [dbo].[ChatMessage] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [NguoiDungId] INT NULL,
    [SessionId] NVARCHAR(50) NOT NULL,
    [NoiDung] NVARCHAR(MAX) NOT NULL,
    [LoaiTinNhan] NVARCHAR(20) NOT NULL, -- User, Bot
    [ThoiGian] DATETIME NOT NULL DEFAULT GETDATE(),
    [DaDoc] BIT NOT NULL DEFAULT 0,
    CONSTRAINT FK_ChatMessage_NguoiDung FOREIGN KEY ([NguoiDungId]) 
        REFERENCES [dbo].[NguoiDung]([Id])
);
GO

CREATE INDEX IX_ChatMessage_SessionId ON [dbo].[ChatMessage]([SessionId]);
CREATE INDEX IX_ChatMessage_NguoiDungId ON [dbo].[ChatMessage]([NguoiDungId]);
GO

-- =============================================
-- Table: HoTroKhachHang (Customer Support)
-- =============================================
CREATE TABLE [dbo].[HoTroKhachHang] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [KhachHangId] INT NOT NULL,
    [TieuDe] NVARCHAR(200) NOT NULL,
    [NoiDung] NVARCHAR(MAX) NOT NULL,
    [LoaiYeuCau] NVARCHAR(50) NOT NULL, -- Support, Complaint, Inquiry
    [TrangThai] NVARCHAR(50) NOT NULL DEFAULT 'Open', -- Open, InProgress, Resolved, Closed
    [MucDoUuTien] NVARCHAR(50) NULL, -- Low, Medium, High, Urgent
    [NgayTao] DATETIME NOT NULL DEFAULT GETDATE(),
    [NgayCapNhat] DATETIME NULL,
    [NgayGiaiQuyet] DATETIME NULL,
    [TraLoi] NVARCHAR(MAX) NULL,
    [NhanVienXuLyId] INT NULL,
    CONSTRAINT FK_HoTroKhachHang_KhachHang FOREIGN KEY ([KhachHangId]) 
        REFERENCES [dbo].[KhachHang]([Id]),
    CONSTRAINT FK_HoTroKhachHang_NhanVien FOREIGN KEY ([NhanVienXuLyId]) 
        REFERENCES [dbo].[NguoiDung]([Id])
);
GO

CREATE INDEX IX_HoTroKhachHang_KhachHangId ON [dbo].[HoTroKhachHang]([KhachHangId]);
CREATE INDEX IX_HoTroKhachHang_TrangThai ON [dbo].[HoTroKhachHang]([TrangThai]);
GO

-- =============================================
-- Insert Sample Data
-- =============================================

-- Insert Admin User
INSERT INTO [dbo].[NguoiDung] ([HoTen], [Email], [MatKhau], [SoDienThoai], [DiaChi], [VaiTro], [NgayTao], [TrangThai])
VALUES 
(N'Administrator', 'admin@chothuexeoto.com', 'Admin@123', '0123456789', N'Hà Nội', 'Admin', GETDATE(), 1);

-- Insert Sample Supplier
INSERT INTO [dbo].[NguoiDung] ([HoTen], [Email], [MatKhau], [SoDienThoai], [DiaChi], [VaiTro], [NgayTao], [TrangThai])
VALUES 
(N'Nhà Cung Cấp Demo', 'nhacungcap@example.com', 'Ncc@123', '0987654321', N'TP. Hồ Chí Minh', 'NhaCungCap', GETDATE(), 1);

DECLARE @SupplierId INT = SCOPE_IDENTITY();

-- Insert Sample Cars
INSERT INTO [dbo].[Xe] ([NhaCungCapId], [TenXe], [BienSoXe], [HangXe], [MauXe], [NamSanXuat], [SoChoNgoi], [LoaiXe], [GiaThueTheoNgay], [MoTa], [HinhAnh], [TrangThai], [NgayTao])
VALUES 
(@SupplierId, N'Toyota Vios 2023', '30A-12345', 'Toyota', N'Trắng', 2023, 5, 'Sedan', 500000, N'Xe sedan 5 chỗ, tiết kiệm nhiên liệu, phù hợp đi phố và đường dài', '/images/xe/toyota-vios.jpg', 'Available', GETDATE()),
(@SupplierId, N'Honda CR-V 2023', '30B-67890', 'Honda', N'Đen', 2023, 7, 'SUV', 900000, N'SUV 7 chỗ cao cấp, rộng rãi, phù hợp cho gia đình', '/images/xe/honda-crv.jpg', 'Available', GETDATE()),
(@SupplierId, N'Ford Ranger 2023', '30C-11223', 'Ford', N'Xám', 2023, 5, 'Pickup', 1200000, N'Bán tải mạnh mẽ, phù hợp địa hình khó và chở hàng', '/images/xe/ford-ranger.jpg', 'Available', GETDATE()),
(@SupplierId, N'Mazda CX-5 2023', '30D-99887', 'Mazda', N'Đỏ', 2023, 5, 'SUV', 800000, N'SUV 5 chỗ sang trọng, vận hành êm ái', '/images/xe/mazda-cx5.jpg', 'Available', GETDATE()),
(@SupplierId, N'Hyundai Accent 2023', '30E-55566', 'Hyundai', N'Bạc', 2023, 5, 'Sedan', 450000, N'Xe sedan tiết kiệm, giá cả phải chăng', '/images/xe/hyundai-accent.jpg', 'Available', GETDATE());

-- Insert Sample Customer
INSERT INTO [dbo].[NguoiDung] ([HoTen], [Email], [MatKhau], [SoDienThoai], [DiaChi], [VaiTro], [NgayTao], [TrangThai])
VALUES 
(N'Nguyễn Văn A', 'khachhang@example.com', 'Kh@123', '0912345678', N'Hà Nội', 'KhachHang', GETDATE(), 1);

DECLARE @CustomerId INT = SCOPE_IDENTITY();

-- Insert Customer Details
INSERT INTO [dbo].[KhachHang] ([NguoiDungId], [CMND], [BangLai], [NgaySinh], [GioiTinh], [DiaChiChiTiet], [DaXacThuc], [NgayDangKy])
VALUES 
(@CustomerId, '001234567890', 'B2-123456', '1990-01-01', N'Nam', N'123 Đường ABC, Quận 1, Hà Nội', 1, GETDATE());

GO

PRINT 'Database ChothuexeotoDB created successfully!';
PRINT 'Sample data inserted!';
PRINT '';
PRINT 'Login Credentials:';
PRINT '==================';
PRINT 'Admin: admin@chothuexeoto.com / Admin@123';
PRINT 'Supplier: nhacungcap@example.com / Ncc@123';
PRINT 'Customer: khachhang@example.com / Kh@123';
GO
