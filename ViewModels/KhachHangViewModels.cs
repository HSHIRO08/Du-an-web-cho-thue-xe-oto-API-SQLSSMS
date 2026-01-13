using System;
using System.ComponentModel.DataAnnotations;

namespace Webchothuexeoto.ViewModels
{
    public class KhachHangViewModel
    {
        public int Id { get; set; }

        public int NguoiDungId { get; set; }

        [Display(Name = "H? tên")]
        public string HoTen { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "S? ?i?n tho?i")]
        public string SoDienThoai { get; set; }

        [Display(Name = "CMND/CCCD")]
        public string CMND { get; set; }

        [Display(Name = "B?ng lái xe")]
        public string BangLai { get; set; }

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? NgaySinh { get; set; }

        [Display(Name = "Gi?i tính")]
        public string GioiTinh { get; set; }

        [Display(Name = "??a ch?")]
        public string DiaChiChiTiet { get; set; }

        [Display(Name = "?ã xác th?c")]
        public bool DaXacThuc { get; set; }

        [Display(Name = "Ngày ??ng ký")]
        public DateTime NgayDangKy { get; set; }
    }

    public class CapNhatThongTinKhachHangViewModel
    {
        [Required(ErrorMessage = "Vui lòng nh?p h? tên")]
        [Display(Name = "H? tên")]
        [StringLength(100)]
        public string HoTen { get; set; }

        [Required(ErrorMessage = "Vui lòng nh?p s? ?i?n tho?i")]
        [Display(Name = "S? ?i?n tho?i")]
        [Phone(ErrorMessage = "S? ?i?n tho?i không h?p l?")]
        public string SoDienThoai { get; set; }

        [Display(Name = "CMND/CCCD")]
        [StringLength(20)]
        public string CMND { get; set; }

        [Display(Name = "B?ng lái xe")]
        [StringLength(20)]
        public string BangLai { get; set; }

        [Display(Name = "Ngày sinh")]
        [DataType(DataType.Date)]
        public DateTime? NgaySinh { get; set; }

        [Display(Name = "Gi?i tính")]
        public string GioiTinh { get; set; }

        [Display(Name = "??a ch?")]
        [StringLength(500)]
        public string DiaChiChiTiet { get; set; }
    }
}
