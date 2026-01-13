using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using Webchothuexeoto.Models;
using Webchothuexeoto.Repositories;
using Webchothuexeoto.ViewModels;
using Webchothuexeoto.Data;

namespace Webchothuexeoto.Services
{
    public interface IXeService
    {
        IEnumerable<XeViewModel> GetDanhSachXe();
        IEnumerable<XeViewModel> TimKiemXe(TimKiemXeViewModel criteria);
        XeViewModel GetXeById(int id);
        ChiTietXeViewModel GetChiTietXe(int id);
        bool KiemTraXeTrong(int xeId, DateTime ngayBatDau, DateTime ngayKetThuc);
        void ThemXe(XeViewModel model, int nhaCungCapId);
        void CapNhatXe(XeViewModel model);
        void XoaXe(int id);
        void CapNhatTrangThaiXe(int xeId, string trangThai);
    }

    public class XeService : IXeService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ChothuexeotoDbContext _context;

        public XeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
            _context = new ChothuexeotoDbContext();
        }

        public IEnumerable<XeViewModel> GetDanhSachXe()
        {
            var danhSachXe = _context.Xe
                .Include(x => x.NhaCungCapId)
                .Where(x => x.TrangThai == "Available")
                .ToList();
            
            return danhSachXe.Select(x => new XeViewModel
            {
                Id = x.Id,
                TenXe = x.TenXe,
                BienSoXe = x.BienSoXe,
                HangXe = x.HangXe,
                MauXe = x.MauXe,
                NamSanXuat = x.NamSanXuat,
                SoChoNgoi = x.SoChoNgoi,
                LoaiXe = x.LoaiXe,
                GiaThueTheoNgay = x.GiaThueTheoNgay,
                MoTa = x.MoTa,
                HinhAnh = x.HinhAnh,
                TrangThai = x.TrangThai,
                //TenNhaCungCap = x.NhaCungCap != null ? x.NhaCungCap.HoTen : ""
            });
        }

        public IEnumerable<XeViewModel> TimKiemXe(TimKiemXeViewModel criteria)
        {
            var query = _context.Xe
                .Include(x => x.NhaCungCapId)
                .Where(x => x.TrangThai == "Available");

            if (!string.IsNullOrEmpty(criteria.LoaiXe))
            {
                query = query.Where(x => x.LoaiXe == criteria.LoaiXe);
            }

            if (!string.IsNullOrEmpty(criteria.HangXe))
            {
                query = query.Where(x => x.HangXe.Contains(criteria.HangXe));
            }

            if (criteria.SoChoNgoi.HasValue)
            {
                query = query.Where(x => x.SoChoNgoi >= criteria.SoChoNgoi.Value);
            }

            if (criteria.GiaTu.HasValue)
            {
                query = query.Where(x => x.GiaThueTheoNgay >= criteria.GiaTu.Value);
            }

            if (criteria.GiaDen.HasValue)
            {
                query = query.Where(x => x.GiaThueTheoNgay <= criteria.GiaDen.Value);
            }

            return query.ToList().Select(x => new XeViewModel
            {
                Id = x.Id,
                TenXe = x.TenXe,
                BienSoXe = x.BienSoXe,
                HangXe = x.HangXe,
                MauXe = x.MauXe,
                NamSanXuat = x.NamSanXuat,
                SoChoNgoi = x.SoChoNgoi,
                LoaiXe = x.LoaiXe,
                GiaThueTheoNgay = x.GiaThueTheoNgay,
                MoTa = x.MoTa,
                HinhAnh = x.HinhAnh,
                TrangThai = x.TrangThai,
                //TenNhaCungCap = x.NhaCungCap != null ? x.NhaCungCap.HoTen : ""
            });
        }

        public XeViewModel GetXeById(int id)
        {
            var xe = _context.Xe
                .Include(x => x.NhaCungCapId)
                .FirstOrDefault(x => x.Id == id);
                
            if (xe == null) return null;

            return new XeViewModel
            {
                Id = xe.Id,
                TenXe = xe.TenXe,
                BienSoXe = xe.BienSoXe,
                HangXe = xe.HangXe,
                MauXe = xe.MauXe,
                NamSanXuat = xe.NamSanXuat,
                SoChoNgoi = xe.SoChoNgoi,
                LoaiXe = xe.LoaiXe,
                GiaThueTheoNgay = xe.GiaThueTheoNgay,
                MoTa = xe.MoTa,
                HinhAnh = xe.HinhAnh,
                TrangThai = xe.TrangThai,
                //TenNhaCungCap = xe.NhaCungCap != null ? xe.NhaCungCap.HoTen : ""
            };
        }

        public ChiTietXeViewModel GetChiTietXe(int id)
        {
            var xe = _context.Xe
                .Include(x => x.NhaCungCapId)
                .FirstOrDefault(x => x.Id == id);
                
            if (xe == null) return null;

            var danhGia = _context.LichSuThue
                .Include(l => l.KhachHang)
                .Include(l => l.KhachHang.NguoiDung)
                .Where(l => l.XeId == id && l.DanhGia.HasValue)
                .OrderByDescending(l => l.NgayTraXe)
                .Take(10)
                .ToList()
                .Select(l => new DanhGiaXeViewModel
                {
                    TenKhachHang = l.KhachHang != null && l.KhachHang.NguoiDung != null ? l.KhachHang.NguoiDung.HoTen : "Khách hàng",
                    DiemDanhGia = l.DanhGia.Value,
                    NhanXet = l.NhanXet,
                    NgayDanhGia = l.NgayTraXe ?? DateTime.Now
                })
                .ToList();

            return new ChiTietXeViewModel
            {
                Xe = GetXeById(id),
                DanhSachDanhGia = danhGia,
                DiemTrungBinh = danhGia.Any() ? danhGia.Average(d => d.DiemDanhGia) : 0,
                TongDanhGia = danhGia.Count
            };
        }

        public bool KiemTraXeTrong(int xeId, DateTime ngayBatDau, DateTime ngayKetThuc)
        {
            return !_context.DatXe.Any(d =>
                d.XeId == xeId &&
                (d.TrangThai == "Confirmed" || d.TrangThai == "InProgress") &&
                ((d.NgayBatDau >= ngayBatDau && d.NgayBatDau < ngayKetThuc) ||
                 (d.NgayKetThuc > ngayBatDau && d.NgayKetThuc <= ngayKetThuc) ||
                 (d.NgayBatDau <= ngayBatDau && d.NgayKetThuc >= ngayKetThuc)));
        }

        public void ThemXe(XeViewModel model, int nhaCungCapId)
        {
            var xe = new Xe
            {
                NhaCungCapId = nhaCungCapId,
                TenXe = model.TenXe,
                BienSoXe = model.BienSoXe,
                HangXe = model.HangXe,
                MauXe = model.MauXe,
                NamSanXuat = model.NamSanXuat,
                SoChoNgoi = model.SoChoNgoi,
                LoaiXe = model.LoaiXe,
                GiaThueTheoNgay = model.GiaThueTheoNgay,
                MoTa = model.MoTa,
                HinhAnh = model.HinhAnh,
                TrangThai = "Available",
                NgayTao = DateTime.Now
            };

            _context.Xe.Add(xe);
            _context.SaveChanges();
        }

        public void CapNhatXe(XeViewModel model)
        {
            var xe = _context.Xe.Find(model.Id);
            if (xe == null)
                throw new Exception("Không tìm thấy xe");

            xe.TenXe = model.TenXe;
            xe.BienSoXe = model.BienSoXe;
            xe.HangXe = model.HangXe;
            xe.MauXe = model.MauXe;
            xe.NamSanXuat = model.NamSanXuat;
            xe.SoChoNgoi = model.SoChoNgoi;
            xe.LoaiXe = model.LoaiXe;
            xe.GiaThueTheoNgay = model.GiaThueTheoNgay;
            xe.MoTa = model.MoTa;
            xe.HinhAnh = model.HinhAnh;
            xe.TrangThai = model.TrangThai;
            xe.NgayCapNhat = DateTime.Now;

            _context.SaveChanges();
        }

        public void XoaXe(int id)
        {
            var xe = _context.Xe.Find(id);
            if (xe == null)
                throw new Exception("Không tìm thấy xe");

            var hasActiveBookings = _context.DatXe.Any(d => d.XeId == id &&
                (d.TrangThai == "Pending" || d.TrangThai == "Confirmed" || d.TrangThai == "InProgress"));

            if (hasActiveBookings)
                throw new Exception("Không thể xóa xe đang có còn đang hoạt động");

            _context.Xe.Remove(xe);
            _context.SaveChanges();
        }

        public void CapNhatTrangThaiXe(int xeId, string trangThai)
        {
            var xe = _context.Xe.Find(xeId);
            if (xe == null)
                throw new Exception("Không tìm thấy xe");

            xe.TrangThai = trangThai;
            xe.NgayCapNhat = DateTime.Now;

            _context.SaveChanges();
        }
    }
}
