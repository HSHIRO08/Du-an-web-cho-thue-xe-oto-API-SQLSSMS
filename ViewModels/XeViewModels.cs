using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Webchothuexeoto.ViewModels
{
    public class XeViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên xe")]
        [Display(Name = "Tên xe")]
        public string TenXe { get; set; }

        [Display(Name = "Biển số xe")]
        public string BienSoXe { get; set; }

        [Display(Name = "Hãng xe")]
        public string HangXe { get; set; }

        [Display(Name = "Màu xe")]
        public string MauXe { get; set; }

        [Display(Name = "Năm sản xuất")]
        public int NamSanXuat { get; set; }

        [Display(Name = "Số chỗ ngồi")]
        public int SoChoNgoi { get; set; }

        [Display(Name = "Loại xe")]
        public string LoaiXe { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá thuê")]
        [Display(Name = "Giá thuê theo ngày (VNĐ)")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public decimal GiaThueTheoNgay { get; set; }

        [Display(Name = "Mô tả")]
        public string MoTa { get; set; }

        [Display(Name = "Hình ảnh")]
        public string HinhAnh { get; set; }

        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; }

        public string TenNhaCungCap { get; set; }
    }

    public class TimKiemXeViewModel
    {
        [Display(Name = "Ngày bắt đầu")]
        [DataType(DataType.Date)]
        public DateTime? NgayBatDau { get; set; }

        [Display(Name = "Ngày kết thúc")]
        [DataType(DataType.Date)]
        public DateTime? NgayKetThuc { get; set; }

        [Display(Name = "Loại xe")]
        public string LoaiXe { get; set; }

        [Display(Name = "Hãng xe")]
        public string HangXe { get; set; }

        [Display(Name = "Sỗ chỗ ngồi")]
        public int? SoChoNgoi { get; set; }

        [Display(Name = "Giá từ")]
        public decimal? GiaTu { get; set; }

        [Display(Name = "Giá đến")]
        public decimal? GiaDen { get; set; }

        [Display(Name = "Địa điểm")]
        public string DiaDiem { get; set; }

        public List<XeViewModel> DanhSachXe { get; set; }
    }

    public class ChiTietXeViewModel
    {
        public XeViewModel Xe { get; set; }
        public List<DanhGiaXeViewModel> DanhSachDanhGia { get; set; }
        public double DiemTrungBinh { get; set; }
        public int TongDanhGia { get; set; }
    }

    public class DanhGiaXeViewModel
    {
        public string TenKhachHang { get; set; }
        public int DiemDanhGia { get; set; }
        public string NhanXet { get; set; }
        public DateTime NgayDanhGia { get; set; }
    }
}
