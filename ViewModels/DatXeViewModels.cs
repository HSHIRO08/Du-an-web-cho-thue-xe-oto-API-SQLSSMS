using System;
using System.ComponentModel.DataAnnotations;

namespace Webchothuexeoto.ViewModels
{
    public class DatXeViewModel
    {
        public int Id { get; set; }

        public int XeId { get; set; }

        public string TenXe { get; set; }

        public string BienSoXe { get; set; }

        public string HinhAnhXe { get; set; }

        [Required(ErrorMessage = "Vui lòng ch?n ngày b?t ??u")]
        [Display(Name = "Ngày b?t ??u")]
        [DataType(DataType.Date)]
        public DateTime NgayBatDau { get; set; }

        [Required(ErrorMessage = "Vui lòng ch?n ngày k?t thúc")]
        [Display(Name = "Ngày k?t thúc")]
        [DataType(DataType.Date)]
        public DateTime NgayKetThuc { get; set; }

        [Display(Name = "S? ngày thuê")]
        public int SoNgayThue { get; set; }

        [Display(Name = "Giá thuê theo ngày")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public decimal GiaTheoNgay { get; set; }

        [Display(Name = "T?ng ti?n")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public decimal TongTien { get; set; }

        [Display(Name = "??a ?i?m nh?n xe")]
        public string DiaDiemNhan { get; set; }

        [Display(Name = "??a ?i?m tr? xe")]
        public string DiaDiemTra { get; set; }

        [Display(Name = "Ghi chú")]
        public string GhiChu { get; set; }

        [Display(Name = "Tr?ng thái")]
        public string TrangThai { get; set; }

        public DateTime NgayDat { get; set; }

        // Thông tin khách hàng
        public int KhachHangId { get; set; }
        public string TenKhachHang { get; set; }
        public string SoDienThoaiKhachHang { get; set; }
    }

    public class XacNhanDatXeViewModel
    {
        public DatXeViewModel ThongTinDatXe { get; set; }

        [Required(ErrorMessage = "Vui lòng ch?n ph??ng th?c thanh toán")]
        [Display(Name = "Ph??ng th?c thanh toán")]
        public string PhuongThucThanhToan { get; set; }

        [Display(Name = "Mã gi?m giá")]
        public string MaGiamGia { get; set; }

        [Display(Name = "??ng ý ?i?u kho?n")]
        public bool DongYDieuKhoan { get; set; }
    }

    public class QuanLyDatXeViewModel
    {
        public int Id { get; set; }
        public string MaDatXe { get; set; }
        public string TenKhachHang { get; set; }
        public string SoDienThoai { get; set; }
        public string TenXe { get; set; }
        public string BienSoXe { get; set; }
        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public int SoNgayThue { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; }
        public DateTime NgayDat { get; set; }
    }
}
