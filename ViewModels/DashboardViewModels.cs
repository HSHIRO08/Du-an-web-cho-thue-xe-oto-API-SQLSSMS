using System;
using System.Collections.Generic;

namespace Webchothuexeoto.ViewModels
{
    public class DashboardKhachHangViewModel
    {
        public int TongDonDat { get; set; }
        public int DonDangThue { get; set; }
        public int DonHoanThanh { get; set; }
        public int DonDaHuy { get; set; }
        public decimal TongChiTieu { get; set; }
        public List<DatXeViewModel> DonDatGanDay { get; set; }
        public List<XeViewModel> XeGoiY { get; set; }
    }

    public class DashboardNhaCungCapViewModel
    {
        public int TongXe { get; set; }
        public int XeDangThue { get; set; }
        public int XeSanSang { get; set; }
        public int XeBaoTri { get; set; }
        public decimal DoanhThuThang { get; set; }
        public decimal DoanhThuNam { get; set; }
        public List<ThongKeDoanhThuTheoThang> BieuDoDoanhThu { get; set; }
        public List<XeViewModel> XePhoBien { get; set; }
        public List<QuanLyDatXeViewModel> DonDatMoi { get; set; }
    }

    public class DashboardAdminViewModel
    {
        public int TongNguoiDung { get; set; }
        public int TongKhachHang { get; set; }
        public int TongNhaCungCap { get; set; }
        public int TongXe { get; set; }
        public int TongDonDat { get; set; }
        public int DonDatMoi { get; set; }
        public decimal DoanhThuThang { get; set; }
        public decimal DoanhThuNam { get; set; }
        public decimal TyLeHoanThanh { get; set; }
        public List<ThongKeDoanhThuTheoThang> BieuDoDoanhThu { get; set; }
        public List<ThongKeXePhoBien> XePhoBien { get; set; }
        public List<ThongKeNhaCungCap> NhaCungCapTopDoanhThu { get; set; }
        public List<HoTroKhachHangViewModel> YeuCauHoTroMoi { get; set; }
    }

    public class ThongKeDoanhThuTheoThang
    {
        public int Thang { get; set; }
        public int Nam { get; set; }
        public decimal DoanhThu { get; set; }
        public int SoDonDat { get; set; }
    }

    public class ThongKeXePhoBien
    {
        public int XeId { get; set; }
        public string TenXe { get; set; }
        public string HinhAnh { get; set; }
        public int SoLanThue { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class ThongKeNhaCungCap
    {
        public int NhaCungCapId { get; set; }
        public string TenNhaCungCap { get; set; }
        public int SoXe { get; set; }
        public int SoDonDat { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class HoTroKhachHangViewModel
    {
        public int Id { get; set; }
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public string LoaiYeuCau { get; set; }
        public string TrangThai { get; set; }
        public string MucDoUuTien { get; set; }
        public DateTime NgayTao { get; set; }
        public string TenKhachHang { get; set; }
    }
}
