using System;
using System.ComponentModel.DataAnnotations;

namespace Webchothuexeoto.ViewModels
{
    public class ThanhToanViewModel
    {
        public int Id { get; set; }

        public int DatXeId { get; set; }

        [Display(Name = "Mã giao dịch")]
        public string MaGiaoDich { get; set; }

        [Display(Name = "Số tiền")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public decimal SoTien { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn phương thức thanh toán")]
        [Display(Name = "Phương thức thanh toán")]
        public string PhuongThucThanhToan { get; set; }

        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; }

        [Display(Name = "Ngày thanh toán")]
        public DateTime NgayThanhToan { get; set; }

        [Display(Name = "Ghi chú")]
        public string GhiChu { get; set; }

        public DatXeViewModel ThongTinDatXe { get; set; }
    }

    public class HoaDonViewModel
    {
        public int Id { get; set; }

        [Display(Name = "Mã hóa đơn")]
        public string MaHoaDon { get; set; }

        [Display(Name = "Tổng tiền thuê")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public decimal TongTienThue { get; set; }

        [Display(Name = "Phí dịch vụ")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public decimal PhiDichVu { get; set; }

        [Display(Name = "Giảm giá")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public decimal GiamGia { get; set; }

        [Display(Name = "Tổng thanh toán")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public decimal TongThanhToan { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime NgayTao { get; set; }

        [Display(Name = "Trạng thái")]
        public string TrangThai { get; set; }

        public DatXeViewModel ThongTinDatXe { get; set; }
        public string TenKhachHang { get; set; }
        public string EmailKhachHang { get; set; }
    }
}
