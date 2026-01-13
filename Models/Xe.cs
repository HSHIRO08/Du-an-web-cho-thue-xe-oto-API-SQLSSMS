using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Webchothuexeoto.Models
{
    [Table("Xe")]
    public class Xe
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("NhaCungCap")]
        public int NhaCungCapId { get; set; }

        [Required]
        [StringLength(100)]
        public string TenXe { get; set; }

        [StringLength(50)]
        public string BienSoXe { get; set; }

        [StringLength(50)]
        public string HangXe { get; set; }

        [StringLength(50)]
        public string MauXe { get; set; }

        public int NamSanXuat { get; set; }

        public int SoChoNgoi { get; set; }

        [StringLength(50)]
        public string LoaiXe { get; set; } // Sedan, SUV, etc.

        public decimal GiaThueTheoNgay { get; set; }

        [StringLength(1000)]
        public string MoTa { get; set; }

        [StringLength(500)]
        public string HinhAnh { get; set; }

        [Required]
        [StringLength(50)]
        public string TrangThai { get; set; } // Available, Rented, Maintenance

        public DateTime NgayTao { get; set; }

        public DateTime? NgayCapNhat { get; set; }

        // Navigation property
        public virtual NguoiDung NhaCungCap { get; set; }
    }
}
