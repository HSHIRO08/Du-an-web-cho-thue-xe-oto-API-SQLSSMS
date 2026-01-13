using System.Data.Entity;
using Webchothuexeoto.Models;

namespace Webchothuexeoto.Data
{
    public class ChothuexeotoDbContext : DbContext
    {
        public ChothuexeotoDbContext() : base("name=ChothuexeotoConnection")
        {
            Database.SetInitializer<ChothuexeotoDbContext>(null);
        }

        public DbSet<NguoiDung> NguoiDung { get; set; }
        public DbSet<KhachHang> KhachHang { get; set; }
        public DbSet<Xe> Xe { get; set; }
        public DbSet<DatXe> DatXe { get; set; }
        public DbSet<ThanhToan> ThanhToan { get; set; }
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<LichSuThue> LichSuThue { get; set; }
        public DbSet<ChatMessage> ChatMessage { get; set; }
        public DbSet<HoTroKhachHang> HoTroKhachHang { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // KhachHang -> NguoiDung (Many-to-One)
            modelBuilder.Entity<KhachHang>()
                .HasRequired(k => k.NguoiDung)
                .WithMany()
                .HasForeignKey(k => k.NguoiDungId)
                .WillCascadeOnDelete(false);

            // Xe -> NhaCungCap (Many-to-One)
            modelBuilder.Entity<Xe>()
                .HasRequired(x => x.NhaCungCap)
                .WithMany()
                .HasForeignKey(x => x.NhaCungCapId)
                .WillCascadeOnDelete(false);

            // DatXe -> KhachHang (Many-to-One)
            modelBuilder.Entity<DatXe>()
                .HasRequired(d => d.KhachHang)
                .WithMany()
                .HasForeignKey(d => d.KhachHangId)
                .WillCascadeOnDelete(false);

            // DatXe -> Xe (Many-to-One)
            modelBuilder.Entity<DatXe>()
                .HasRequired(d => d.Xe)
                .WithMany()
                .HasForeignKey(d => d.XeId)
                .WillCascadeOnDelete(false);

            // ThanhToan -> DatXe (Many-to-One)
            modelBuilder.Entity<ThanhToan>()
                .HasRequired(t => t.DatXe)
                .WithMany()
                .HasForeignKey(t => t.DatXeId)
                .WillCascadeOnDelete(false);

            // HoaDon -> DatXe (Many-to-One)
            modelBuilder.Entity<HoaDon>()
                .HasRequired(h => h.DatXe)
                .WithMany()
                .HasForeignKey(h => h.DatXeId)
                .WillCascadeOnDelete(false);

            // LichSuThue -> Xe
            modelBuilder.Entity<LichSuThue>()
                .HasRequired(l => l.Xe)
                .WithMany()
                .HasForeignKey(l => l.XeId)
                .WillCascadeOnDelete(false);

            // LichSuThue -> KhachHang
            modelBuilder.Entity<LichSuThue>()
                .HasRequired(l => l.KhachHang)
                .WithMany()
                .HasForeignKey(l => l.KhachHangId)
                .WillCascadeOnDelete(false);

            // LichSuThue -> DatXe
            modelBuilder.Entity<LichSuThue>()
                .HasRequired(l => l.DatXe)
                .WithMany()
                .HasForeignKey(l => l.DatXeId)
                .WillCascadeOnDelete(false);

            // ChatMessage -> NguoiDung (optional)
            modelBuilder.Entity<ChatMessage>()
                .HasOptional(c => c.NguoiDung)
                .WithMany()
                .HasForeignKey(c => c.NguoiDungId)
                .WillCascadeOnDelete(false);

            // HoTroKhachHang -> KhachHang
            modelBuilder.Entity<HoTroKhachHang>()
                .HasRequired(h => h.KhachHang)
                .WithMany()
                .HasForeignKey(h => h.KhachHangId)
                .WillCascadeOnDelete(false);

            // HoTroKhachHang -> NhanVienXuLy (optional)
            modelBuilder.Entity<HoTroKhachHang>()
                .HasOptional(h => h.NhanVienXuLy)
                .WithMany()
                .HasForeignKey(h => h.NhanVienXuLyId)
                .WillCascadeOnDelete(false);

            // Configure decimal precision
            modelBuilder.Entity<Xe>()
                .Property(x => x.GiaThueTheoNgay)
                .HasPrecision(18, 2);

            modelBuilder.Entity<DatXe>()
                .Property(d => d.GiaTheoNgay)
                .HasPrecision(18, 2);

            modelBuilder.Entity<DatXe>()
                .Property(d => d.TongTien)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ThanhToan>()
                .Property(t => t.SoTien)
                .HasPrecision(18, 2);

            modelBuilder.Entity<HoaDon>()
                .Property(h => h.TongTienThue)
                .HasPrecision(18, 2);

            modelBuilder.Entity<HoaDon>()
                .Property(h => h.PhiDichVu)
                .HasPrecision(18, 2);

            modelBuilder.Entity<HoaDon>()
                .Property(h => h.GiamGia)
                .HasPrecision(18, 2);

            modelBuilder.Entity<HoaDon>()
                .Property(h => h.TongThanhToan)
                .HasPrecision(18, 2);

            modelBuilder.Entity<LichSuThue>()
                .Property(l => l.PhiPhatSinh)
                .HasPrecision(18, 2);
        }
    }
}
