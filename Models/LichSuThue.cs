using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Webchothuexeoto.Models
{
    [Table("LichSuThue")]
    public class LichSuThue
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Xe")]
        public int XeId { get; set; }

        [ForeignKey("KhachHang")]
        public int KhachHangId { get; set; }

        [ForeignKey("DatXe")]
        public int DatXeId { get; set; }

        public DateTime NgayNhanXe { get; set; }

        public DateTime? NgayTraXe { get; set; }

        public int KmBatDau { get; set; }

        public int? KmKetThuc { get; set; }

        public decimal? PhiPhatSinh { get; set; }

        [StringLength(1000)]
        public string GhiChuNhanXe { get; set; }

        [StringLength(1000)]
        public string GhiChuTraXe { get; set; }

        [StringLength(50)]
        public string TrangThaiXe { get; set; } // Good, Minor Damage, Major Damage

        public int? DanhGia { get; set; } // 1-5 stars

        [StringLength(1000)]
        public string NhanXet { get; set; }

        // Navigation properties
        public virtual Xe Xe { get; set; }
        public virtual KhachHang KhachHang { get; set; }
        public virtual DatXe DatXe { get; set; }
    }
}
