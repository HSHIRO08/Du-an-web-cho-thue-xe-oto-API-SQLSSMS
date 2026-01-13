using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Webchothuexeoto.Models
{
    [Table("HoaDon")]
    public class HoaDon
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("DatXe")]
        public int DatXeId { get; set; }

        [Required]
        [StringLength(50)]
        public string MaHoaDon { get; set; }

        public decimal TongTienThue { get; set; }

        public decimal PhiDichVu { get; set; }

        public decimal GiamGia { get; set; }

        public decimal TongThanhToan { get; set; }

        public DateTime NgayTao { get; set; }

        [Required]
        [StringLength(50)]
        public string TrangThai { get; set; } // Draft, Issued, Paid, Cancelled

        [StringLength(1000)]
        public string GhiChu { get; set; }

        // Navigation property
        public virtual DatXe DatXe { get; set; }
    }
}
