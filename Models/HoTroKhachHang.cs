using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Webchothuexeoto.Models
{
    [Table("HoTroKhachHang")]
    public class HoTroKhachHang
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("KhachHang")]
        public int KhachHangId { get; set; }

        [Required]
        [StringLength(200)]
        public string TieuDe { get; set; }

        [Required]
        public string NoiDung { get; set; }

        [Required]
        [StringLength(50)]
        public string LoaiYeuCau { get; set; } // Support, Complaint, Inquiry

        [Required]
        [StringLength(50)]
        public string TrangThai { get; set; } // Open, InProgress, Resolved, Closed

        [StringLength(50)]
        public string MucDoUuTien { get; set; } // Low, Medium, High, Urgent

        public DateTime NgayTao { get; set; }

        public DateTime? NgayCapNhat { get; set; }

        public DateTime? NgayGiaiQuyet { get; set; }

        public string TraLoi { get; set; }

        [ForeignKey("NhanVienXuLy")]
        public int? NhanVienXuLyId { get; set; }

        // Navigation properties
        public virtual KhachHang KhachHang { get; set; }
        public virtual NguoiDung NhanVienXuLy { get; set; }
    }
}
