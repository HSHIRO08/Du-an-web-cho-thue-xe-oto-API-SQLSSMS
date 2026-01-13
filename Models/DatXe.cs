using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Webchothuexeoto.Models
{
    [Table("DatXe")]
    public class DatXe
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("KhachHang")]
        public int KhachHangId { get; set; }

        [ForeignKey("Xe")]
        public int XeId { get; set; }

        [Required]
        public DateTime NgayBatDau { get; set; }

        [Required]
        public DateTime NgayKetThuc { get; set; }

        public int SoNgayThue { get; set; }

        public decimal GiaTheoNgay { get; set; }

        public decimal TongTien { get; set; }

        [StringLength(500)]
        public string DiaDiemNhan { get; set; }

        [StringLength(500)]
        public string DiaDiemTra { get; set; }

        [StringLength(1000)]
        public string GhiChu { get; set; }

        [Required]
        [StringLength(50)]
        public string TrangThai { get; set; } // Pending, Confirmed, InProgress, Completed, Cancelled

        public DateTime NgayDat { get; set; }

        public DateTime? NgayXacNhan { get; set; }

        public DateTime? NgayHoanThanh { get; set; }

        // Navigation properties
        public virtual KhachHang KhachHang { get; set; }
        public virtual Xe Xe { get; set; }
    }
}
