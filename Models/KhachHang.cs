using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Webchothuexeoto.Models
{
    [Table("KhachHang")]
    public class KhachHang
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("NguoiDung")]
        public int NguoiDungId { get; set; }

        [StringLength(50)]
        public string CMND { get; set; }

        [StringLength(50)]
        public string BangLai { get; set; }

        public DateTime? NgaySinh { get; set; }

        [StringLength(10)]
        public string GioiTinh { get; set; }

        [StringLength(500)]
        public string DiaChiChiTiet { get; set; }

        public bool DaXacThuc { get; set; }

        public DateTime NgayDangKy { get; set; }

        // Navigation property
        public virtual NguoiDung NguoiDung { get; set; }
    }
}
