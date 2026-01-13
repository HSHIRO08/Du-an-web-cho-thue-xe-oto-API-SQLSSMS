using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Webchothuexeoto.Models
{
    [Table("ChatMessage")]
    public class ChatMessage
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("NguoiDung")]
        public int? NguoiDungId { get; set; }

        [Required]
        [StringLength(50)]
        public string SessionId { get; set; }

        [Required]
        public string NoiDung { get; set; }

        [Required]
        [StringLength(20)]
        public string LoaiTinNhan { get; set; } // User, Bot

        public DateTime ThoiGian { get; set; }

        public bool DaDoc { get; set; }

        // Navigation property
        public virtual NguoiDung NguoiDung { get; set; }
    }
}
