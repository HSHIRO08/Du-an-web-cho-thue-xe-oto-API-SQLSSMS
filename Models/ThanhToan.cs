using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Webchothuexeoto.Models
{
    [Table("ThanhToan")]
    public class ThanhToan
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("DatXe")]
        public int DatXeId { get; set; }

        [Required]
        [StringLength(50)]
        public string MaGiaoDich { get; set; }

        public decimal SoTien { get; set; }

        [Required]
        [StringLength(50)]
        public string PhuongThucThanhToan { get; set; } // Online, Cash, BankTransfer

        [Required]
        [StringLength(50)]
        public string TrangThai { get; set; } // Pending, Completed, Failed, Refunded

        public DateTime NgayThanhToan { get; set; }

        public DateTime? NgayXacNhan { get; set; }

        [StringLength(1000)]
        public string GhiChu { get; set; }

        // Navigation property
        public virtual DatXe DatXe { get; set; }
    }
}
