using System;
using System.Data.Entity.Migrations;
using System.Linq;
using Webchothuexeoto.Data;
using Webchothuexeoto.Models;

namespace Webchothuexeoto.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<ChothuexeotoDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
            ContextKey = "Webchothuexeoto.Data.ChothuexeotoDbContext";
        }

        protected override void Seed(ChothuexeotoDbContext context)
        {
            // Seed Admin user
            var adminUser = context.NguoiDung.FirstOrDefault(u => u.Email == "admin@chothuexeoto.com");
            if (adminUser == null)
            {
                adminUser = new NguoiDung
                {
                    HoTen = "Administrator",
                    Email = "admin@chothuexeoto.com",
                    MatKhau = "Admin@123", // Note: Should be hashed in production
                    SoDienThoai = "0123456789",
                    DiaChi = "Hà Nội",
                    VaiTro = "Admin",
                    NgayTao = DateTime.Now,
                    TrangThai = true
                };
                context.NguoiDung.Add(adminUser);
            }

            // Seed sample Supplier (Nhà cung c?p)
            var supplier = context.NguoiDung.FirstOrDefault(u => u.Email == "nhacungcap@example.com");
            if (supplier == null)
            {
                supplier = new NguoiDung
                {
                    HoTen = "Nhà Cung Cấp Demo",
                    Email = "nhacungcap@example.com",
                    MatKhau = "Ncc@123",
                    SoDienThoai = "0987654321",
                    DiaChi = "TP. Hồ Chí Minh",
                    VaiTro = "NhaCungCap",
                    NgayTao = DateTime.Now,
                    TrangThai = true
                };
                context.NguoiDung.Add(supplier);
                context.SaveChanges();

                // Seed sample cars
                var sampleCars = new[]
                {
                    new Xe
                    {
                        NhaCungCapId = supplier.Id,
                        TenXe = "Toyota Vios 2023",
                        BienSoXe = "30A-12345",
                        HangXe = "Toyota",
                        MauXe = "Trống",
                        NamSanXuat = 2023,
                        SoChoNgoi = 5,
                        LoaiXe = "Sedan",
                        GiaThueTheoNgay = 500000,
                        MoTa = "Xe sedan 5 chỗ, tiết kiệm nhiên liệu, phù hợp đi đường dài",
                        HinhAnh = "/images/toyota-vios.jpg",
                        TrangThai = "Available",
                        NgayTao = DateTime.Now
                    },
                    new Xe
                    {
                        NhaCungCapId = supplier.Id,
                        TenXe = "Honda CR-V 2023",
                        BienSoXe = "30B-67890",
                        HangXe = "Honda",
                        MauXe = "Đen",
                        NamSanXuat = 2023,
                        SoChoNgoi = 7,
                        LoaiXe = "SUV",
                        GiaThueTheoNgay = 900000,
                        MoTa = "SUV 7 chỗ cao cấp, rộng rãi, phù hợp cho gia đình",
                        HinhAnh = "/images/honda-crv.jpg",
                        TrangThai = "Available",
                        NgayTao = DateTime.Now
                    },
                    new Xe
                    {
                        NhaCungCapId = supplier.Id,
                        TenXe = "Ford Ranger 2023",
                        BienSoXe = "30C-11223",
                        HangXe = "Ford",
                        MauXe = "Xám",
                        NamSanXuat = 2023,
                        SoChoNgoi = 5,
                        LoaiXe = "Pickup",
                        GiaThueTheoNgay = 1200000,
                        MoTa = "Bán tải mạnh mẽ, phù hợp địa hình khó và chở hàng",
                        HinhAnh = "/images/ford-ranger.jpg",
                        TrangThai = "Available",
                        NgayTao = DateTime.Now
                    },
                    new Xe
                    {
                        NhaCungCapId = supplier.Id,
                        TenXe = "Mazda CX-5 2023",
                        BienSoXe = "30D-99887",
                        HangXe = "Mazda",
                        MauXe = "Đỏ",
                        NamSanXuat = 2023,
                        SoChoNgoi = 5,
                        LoaiXe = "SUV",
                        GiaThueTheoNgay = 800000,
                        MoTa = "SUV 5 chỗ sang trọng, v?n hành êm ái",
                        HinhAnh = "/images/xe/mazda-cx5.jpg",
                        TrangThai = "Available",
                        NgayTao = DateTime.Now
                    }
                };

                context.Xe.AddRange(sampleCars);
            }

            // Seed sample Customer
            var customer = context.NguoiDung.FirstOrDefault(u => u.Email == "khachhang@example.com");
            if (customer == null)
            {
                customer = new NguoiDung
                {
                    HoTen = "Nguyễn Văn A",
                    Email = "khachhang@example.com",
                    MatKhau = "Kh@123",
                    SoDienThoai = "0912345678",
                    DiaChi = "Hà Nội",
                    VaiTro = "KhachHang",
                    NgayTao = DateTime.Now,
                    TrangThai = true
                };
                context.NguoiDung.Add(customer);
                context.SaveChanges();

                var khachHang = new KhachHang
                {
                    NguoiDungId = customer.Id,
                    CMND = "001234567890",
                    BangLai = "B2-123456",
                    NgaySinh = new DateTime(1990, 1, 1),
                    GioiTinh = "Nam",
                    DiaChiChiTiet = "123 Đường ABC, Quận 1, Hà Nội",
                    DaXacThuc = true,
                    NgayDangKy = DateTime.Now
                };
                context.KhachHang.Add(khachHang);
            }

            context.SaveChanges();
        }
    }
}
