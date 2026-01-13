using System;
using Webchothuexeoto.Data;
using Webchothuexeoto.Models;

namespace Webchothuexeoto.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<NguoiDung> NguoiDung { get; }
        IRepository<KhachHang> KhachHang { get; }
        IRepository<Xe> Xe { get; }
        IRepository<DatXe> DatXe { get; }
        IRepository<ThanhToan> ThanhToan { get; }
        IRepository<HoaDon> HoaDon { get; }
        IRepository<LichSuThue> LichSuThue { get; }
        IRepository<ChatMessage> ChatMessage { get; }
        IRepository<HoTroKhachHang> HoTroKhachHang { get; }
        
        int SaveChanges();
    }

    public class UnitOfWork : IUnitOfWork
    {
        private readonly ChothuexeotoDbContext _context;
        
        private IRepository<NguoiDung> _nguoiDung;
        private IRepository<KhachHang> _khachHang;
        private IRepository<Xe> _xe;
        private IRepository<DatXe> _datXe;
        private IRepository<ThanhToan> _thanhToan;
        private IRepository<HoaDon> _hoaDon;
        private IRepository<LichSuThue> _lichSuThue;
        private IRepository<ChatMessage> _chatMessage;
        private IRepository<HoTroKhachHang> _hoTroKhachHang;

        public UnitOfWork(ChothuexeotoDbContext context)
        {
            _context = context;
        }

        public IRepository<NguoiDung> NguoiDung
        {
            get { return _nguoiDung ?? (_nguoiDung = new Repository<NguoiDung>(_context)); }
        }

        public IRepository<KhachHang> KhachHang
        {
            get { return _khachHang ?? (_khachHang = new Repository<KhachHang>(_context)); }
        }

        public IRepository<Xe> Xe
        {
            get { return _xe ?? (_xe = new Repository<Xe>(_context)); }
        }

        public IRepository<DatXe> DatXe
        {
            get { return _datXe ?? (_datXe = new Repository<DatXe>(_context)); }
        }

        public IRepository<ThanhToan> ThanhToan
        {
            get { return _thanhToan ?? (_thanhToan = new Repository<ThanhToan>(_context)); }
        }

        public IRepository<HoaDon> HoaDon
        {
            get { return _hoaDon ?? (_hoaDon = new Repository<HoaDon>(_context)); }
        }

        public IRepository<LichSuThue> LichSuThue
        {
            get { return _lichSuThue ?? (_lichSuThue = new Repository<LichSuThue>(_context)); }
        }

        public IRepository<ChatMessage> ChatMessage
        {
            get { return _chatMessage ?? (_chatMessage = new Repository<ChatMessage>(_context)); }
        }

        public IRepository<HoTroKhachHang> HoTroKhachHang
        {
            get { return _hoTroKhachHang ?? (_hoTroKhachHang = new Repository<HoTroKhachHang>(_context)); }
        }

        public int SaveChanges()
        {
            return _context.SaveChanges();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
