using System;
using System.Data.Entity.Migrations;

namespace Webchothuexeoto.Migrations
{
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.NguoiDung",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    HoTen = c.String(nullable: false, maxLength: 100),
                    Email = c.String(nullable: false, maxLength: 100),
                    MatKhau = c.String(nullable: false, maxLength: 100),
                    SoDienThoai = c.String(maxLength: 20),
                    DiaChi = c.String(maxLength: 500),
                    VaiTro = c.String(nullable: false, maxLength: 20),
                    NgayTao = c.DateTime(nullable: false),
                    TrangThai = c.Boolean(nullable: false),
                })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Email, unique: true);

            CreateTable(
                "dbo.KhachHang",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    NguoiDungId = c.Int(nullable: false),
                    CMND = c.String(maxLength: 50),
                    BangLai = c.String(maxLength: 50),
                    NgaySinh = c.DateTime(),
                    GioiTinh = c.String(maxLength: 10),
                    DiaChiChiTiet = c.String(maxLength: 500),
                    DaXacThuc = c.Boolean(nullable: false),
                    NgayDangKy = c.DateTime(nullable: false),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.NguoiDung", t => t.NguoiDungId)
                .Index(t => t.NguoiDungId);

            CreateTable(
                "dbo.Xe",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    NhaCungCapId = c.Int(nullable: false),
                    TenXe = c.String(nullable: false, maxLength: 100),
                    BienSoXe = c.String(maxLength: 50),
                    HangXe = c.String(maxLength: 50),
                    MauXe = c.String(maxLength: 50),
                    NamSanXuat = c.Int(nullable: false),
                    SoChoNgoi = c.Int(nullable: false),
                    LoaiXe = c.String(maxLength: 50),
                    GiaThueTheoNgay = c.Decimal(nullable: false, precision: 18, scale: 2),
                    MoTa = c.String(maxLength: 1000),
                    HinhAnh = c.String(maxLength: 500),
                    TrangThai = c.String(nullable: false, maxLength: 50),
                    NgayTao = c.DateTime(nullable: false),
                    NgayCapNhat = c.DateTime(),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.NguoiDung", t => t.NhaCungCapId)
                .Index(t => t.NhaCungCapId);

            CreateTable(
                "dbo.DatXe",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    KhachHangId = c.Int(nullable: false),
                    XeId = c.Int(nullable: false),
                    NgayBatDau = c.DateTime(nullable: false),
                    NgayKetThuc = c.DateTime(nullable: false),
                    SoNgayThue = c.Int(nullable: false),
                    GiaTheoNgay = c.Decimal(nullable: false, precision: 18, scale: 2),
                    TongTien = c.Decimal(nullable: false, precision: 18, scale: 2),
                    DiaDiemNhan = c.String(maxLength: 500),
                    DiaDiemTra = c.String(maxLength: 500),
                    GhiChu = c.String(maxLength: 1000),
                    TrangThai = c.String(nullable: false, maxLength: 50),
                    NgayDat = c.DateTime(nullable: false),
                    NgayXacNhan = c.DateTime(),
                    NgayHoanThanh = c.DateTime(),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.KhachHang", t => t.KhachHangId)
                .ForeignKey("dbo.Xe", t => t.XeId)
                .Index(t => t.KhachHangId)
                .Index(t => t.XeId);

            CreateTable(
                "dbo.ThanhToan",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    DatXeId = c.Int(nullable: false),
                    MaGiaoDich = c.String(nullable: false, maxLength: 50),
                    SoTien = c.Decimal(nullable: false, precision: 18, scale: 2),
                    PhuongThucThanhToan = c.String(nullable: false, maxLength: 50),
                    TrangThai = c.String(nullable: false, maxLength: 50),
                    NgayThanhToan = c.DateTime(nullable: false),
                    NgayXacNhan = c.DateTime(),
                    GhiChu = c.String(maxLength: 1000),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DatXe", t => t.DatXeId)
                .Index(t => t.DatXeId)
                .Index(t => t.MaGiaoDich, unique: true);

            CreateTable(
                "dbo.HoaDon",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    DatXeId = c.Int(nullable: false),
                    MaHoaDon = c.String(nullable: false, maxLength: 50),
                    TongTienThue = c.Decimal(nullable: false, precision: 18, scale: 2),
                    PhiDichVu = c.Decimal(nullable: false, precision: 18, scale: 2),
                    GiamGia = c.Decimal(nullable: false, precision: 18, scale: 2),
                    TongThanhToan = c.Decimal(nullable: false, precision: 18, scale: 2),
                    NgayTao = c.DateTime(nullable: false),
                    TrangThai = c.String(nullable: false, maxLength: 50),
                    GhiChu = c.String(maxLength: 1000),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.DatXe", t => t.DatXeId)
                .Index(t => t.DatXeId)
                .Index(t => t.MaHoaDon, unique: true);

            CreateTable(
                "dbo.LichSuThue",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    XeId = c.Int(nullable: false),
                    KhachHangId = c.Int(nullable: false),
                    DatXeId = c.Int(nullable: false),
                    NgayNhanXe = c.DateTime(nullable: false),
                    NgayTraXe = c.DateTime(),
                    KmBatDau = c.Int(nullable: false),
                    KmKetThuc = c.Int(),
                    PhiPhatSinh = c.Decimal(precision: 18, scale: 2),
                    GhiChuNhanXe = c.String(maxLength: 1000),
                    GhiChuTraXe = c.String(maxLength: 1000),
                    TrangThaiXe = c.String(maxLength: 50),
                    DanhGia = c.Int(),
                    NhanXet = c.String(maxLength: 1000),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Xe", t => t.XeId)
                .ForeignKey("dbo.KhachHang", t => t.KhachHangId)
                .ForeignKey("dbo.DatXe", t => t.DatXeId)
                .Index(t => t.XeId)
                .Index(t => t.KhachHangId)
                .Index(t => t.DatXeId);

            CreateTable(
                "dbo.ChatMessage",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    NguoiDungId = c.Int(),
                    SessionId = c.String(nullable: false, maxLength: 50),
                    NoiDung = c.String(nullable: false),
                    LoaiTinNhan = c.String(nullable: false, maxLength: 20),
                    ThoiGian = c.DateTime(nullable: false),
                    DaDoc = c.Boolean(nullable: false),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.NguoiDung", t => t.NguoiDungId)
                .Index(t => t.NguoiDungId)
                .Index(t => t.SessionId);

            CreateTable(
                "dbo.HoTroKhachHang",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    KhachHangId = c.Int(nullable: false),
                    TieuDe = c.String(nullable: false, maxLength: 200),
                    NoiDung = c.String(nullable: false),
                    LoaiYeuCau = c.String(nullable: false, maxLength: 50),
                    TrangThai = c.String(nullable: false, maxLength: 50),
                    MucDoUuTien = c.String(maxLength: 50),
                    NgayTao = c.DateTime(nullable: false),
                    NgayCapNhat = c.DateTime(),
                    NgayGiaiQuyet = c.DateTime(),
                    TraLoi = c.String(),
                    NhanVienXuLyId = c.Int(),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.KhachHang", t => t.KhachHangId)
                .ForeignKey("dbo.NguoiDung", t => t.NhanVienXuLyId)
                .Index(t => t.KhachHangId)
                .Index(t => t.NhanVienXuLyId);
        }

        public override void Down()
        {
            DropForeignKey("dbo.HoTroKhachHang", "NhanVienXuLyId", "dbo.NguoiDung");
            DropForeignKey("dbo.HoTroKhachHang", "KhachHangId", "dbo.KhachHang");
            DropForeignKey("dbo.ChatMessage", "NguoiDungId", "dbo.NguoiDung");
            DropForeignKey("dbo.LichSuThue", "DatXeId", "dbo.DatXe");
            DropForeignKey("dbo.LichSuThue", "KhachHangId", "dbo.KhachHang");
            DropForeignKey("dbo.LichSuThue", "XeId", "dbo.Xe");
            DropForeignKey("dbo.HoaDon", "DatXeId", "dbo.DatXe");
            DropForeignKey("dbo.ThanhToan", "DatXeId", "dbo.DatXe");
            DropForeignKey("dbo.DatXe", "XeId", "dbo.Xe");
            DropForeignKey("dbo.DatXe", "KhachHangId", "dbo.KhachHang");
            DropForeignKey("dbo.Xe", "NhaCungCapId", "dbo.NguoiDung");
            DropForeignKey("dbo.KhachHang", "NguoiDungId", "dbo.NguoiDung");
            
            DropIndex("dbo.HoTroKhachHang", new[] { "NhanVienXuLyId" });
            DropIndex("dbo.HoTroKhachHang", new[] { "KhachHangId" });
            DropIndex("dbo.ChatMessage", new[] { "SessionId" });
            DropIndex("dbo.ChatMessage", new[] { "NguoiDungId" });
            DropIndex("dbo.LichSuThue", new[] { "DatXeId" });
            DropIndex("dbo.LichSuThue", new[] { "KhachHangId" });
            DropIndex("dbo.LichSuThue", new[] { "XeId" });
            DropIndex("dbo.HoaDon", new[] { "MaHoaDon" });
            DropIndex("dbo.HoaDon", new[] { "DatXeId" });
            DropIndex("dbo.ThanhToan", new[] { "MaGiaoDich" });
            DropIndex("dbo.ThanhToan", new[] { "DatXeId" });
            DropIndex("dbo.DatXe", new[] { "XeId" });
            DropIndex("dbo.DatXe", new[] { "KhachHangId" });
            DropIndex("dbo.Xe", new[] { "NhaCungCapId" });
            DropIndex("dbo.KhachHang", new[] { "NguoiDungId" });
            DropIndex("dbo.NguoiDung", new[] { "Email" });
            
            DropTable("dbo.HoTroKhachHang");
            DropTable("dbo.ChatMessage");
            DropTable("dbo.LichSuThue");
            DropTable("dbo.HoaDon");
            DropTable("dbo.ThanhToan");
            DropTable("dbo.DatXe");
            DropTable("dbo.Xe");
            DropTable("dbo.KhachHang");
            DropTable("dbo.NguoiDung");
        }
    }
}
