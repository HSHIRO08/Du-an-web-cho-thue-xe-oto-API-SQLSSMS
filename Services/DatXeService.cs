using System;
using System.Collections.Generic;
using System.Linq;
using Webchothuexeoto.Models;
using Webchothuexeoto.Repositories;
using Webchothuexeoto.ViewModels;

namespace Webchothuexeoto.Services
{
    public interface IDatXeService
    {
        DatXeViewModel GetDatXeById(int id);
        IEnumerable<DatXeViewModel> GetDanhSachDatXeCuaKhachHang(int khachHangId);
        IEnumerable<QuanLyDatXeViewModel> GetDanhSachDatXeCuaNhaCungCap(int nhaCungCapId);
        void TaoDatXe(DatXeViewModel model, int khachHangId);
        void XacNhanDatXe(int datXeId, string phuongThucThanhToan);
        void HuyDatXe(int datXeId);
        void CapNhatTrangThaiDatXe(int datXeId, string trangThai);
        bool KiemTraXeTrong(int xeId, DateTime ngayBatDau, DateTime ngayKetThuc, int? excludeDatXeId = null);
    }

    public class DatXeService : IDatXeService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DatXeService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public DatXeViewModel GetDatXeById(int id)
        {
            var datXe = _unitOfWork.DatXe.GetById(id);
            if (datXe == null) return null;

            return new DatXeViewModel
            {
                Id = datXe.Id,
                XeId = datXe.XeId,
                TenXe = datXe.Xe?.TenXe,
                HinhAnhXe = datXe.Xe?.HinhAnh,
                NgayBatDau = datXe.NgayBatDau,
                NgayKetThuc = datXe.NgayKetThuc,
                SoNgayThue = datXe.SoNgayThue,
                GiaTheoNgay = datXe.GiaTheoNgay,
                TongTien = datXe.TongTien,
                DiaDiemNhan = datXe.DiaDiemNhan,
                DiaDiemTra = datXe.DiaDiemTra,
                GhiChu = datXe.GhiChu,
                TrangThai = datXe.TrangThai,
                NgayDat = datXe.NgayDat
            };
        }

        public IEnumerable<DatXeViewModel> GetDanhSachDatXeCuaKhachHang(int khachHangId)
        {
            var danhSach = _unitOfWork.DatXe
                .Find(d => d.KhachHangId == khachHangId)
                .OrderByDescending(d => d.NgayDat);

            return danhSach.Select(d => new DatXeViewModel
            {
                Id = d.Id,
                XeId = d.XeId,
                TenXe = d.Xe?.TenXe,
                HinhAnhXe = d.Xe?.HinhAnh,
                NgayBatDau = d.NgayBatDau,
                NgayKetThuc = d.NgayKetThuc,
                SoNgayThue = d.SoNgayThue,
                TongTien = d.TongTien,
                TrangThai = d.TrangThai,
                NgayDat = d.NgayDat
            });
        }

        public IEnumerable<QuanLyDatXeViewModel> GetDanhSachDatXeCuaNhaCungCap(int nhaCungCapId)
        {
            var danhSach = _unitOfWork.DatXe
                .Find(d => d.Xe.NhaCungCapId == nhaCungCapId)
                .OrderByDescending(d => d.NgayDat);

            return danhSach.Select(d => new QuanLyDatXeViewModel
            {
                Id = d.Id,
                MaDatXe = "DX" + d.Id.ToString("D6"),
                TenKhachHang = d.KhachHang?.NguoiDung?.HoTen,
                TenXe = d.Xe?.TenXe,
                NgayBatDau = d.NgayBatDau,
                NgayKetThuc = d.NgayKetThuc,
                SoNgayThue = d.SoNgayThue,
                TongTien = d.TongTien,
                TrangThai = d.TrangThai,
                NgayDat = d.NgayDat
            });
        }

        public void TaoDatXe(DatXeViewModel model, int khachHangId)
        {
            // Validate dates
            if (model.NgayKetThuc <= model.NgayBatDau)
                throw new Exception("Ngày kết thúc phải sau ngày bắt đầu");

            // Check if car exists and available
            var xe = _unitOfWork.Xe.GetById(model.XeId);
            if (xe == null)
                throw new Exception("Không tìm thấy xe");

            if (xe.TrangThai != "Available")
                throw new Exception("Xe không khả dụng");

            // Check for conflicts
            if (!KiemTraXeTrong(model.XeId, model.NgayBatDau, model.NgayKetThuc))
                throw new Exception("Xe đã được đặt trong khoảng thời gian này");

            var soNgayThue = (model.NgayKetThuc - model.NgayBatDau).Days;
            var tongTien = soNgayThue * xe.GiaThueTheoNgay;

            var datXe = new DatXe
            {
                KhachHangId = khachHangId,
                XeId = model.XeId,
                NgayBatDau = model.NgayBatDau,
                NgayKetThuc = model.NgayKetThuc,
                SoNgayThue = soNgayThue,
                GiaTheoNgay = xe.GiaThueTheoNgay,
                TongTien = tongTien,
                DiaDiemNhan = model.DiaDiemNhan,
                DiaDiemTra = model.DiaDiemTra,
                GhiChu = model.GhiChu,
                TrangThai = "Pending",
                NgayDat = DateTime.Now
            };

            _unitOfWork.DatXe.Add(datXe);
            _unitOfWork.SaveChanges();
        }

        public void XacNhanDatXe(int datXeId, string phuongThucThanhToan)
        {
            var datXe = _unitOfWork.DatXe.GetById(datXeId);
            if (datXe == null)
                throw new Exception("Không tìm thấy đơn đặt xe");

            if (datXe.TrangThai != "Pending")
                throw new Exception("Không thể xác nhận đơn đặt xe này");

            // Create payment record
            var thanhToan = new ThanhToan
            {
                DatXeId = datXe.Id,
                MaGiaoDich = GenerateMaGiaoDich(),
                SoTien = datXe.TongTien,
                PhuongThucThanhToan = phuongThucThanhToan,
                TrangThai = "Pending",
                NgayThanhToan = DateTime.Now
            };

            _unitOfWork.ThanhToan.Add(thanhToan);

            // Update booking status
            datXe.TrangThai = "Confirmed";
            datXe.NgayXacNhan = DateTime.Now;

            _unitOfWork.DatXe.Update(datXe);
            _unitOfWork.SaveChanges();
        }

        public void HuyDatXe(int datXeId)
        {
            var datXe = _unitOfWork.DatXe.GetById(datXeId);
            if (datXe == null)
                throw new Exception("Không tìm thấy đơn đặt xe");

            if (datXe.TrangThai != "Pending" && datXe.TrangThai != "Confirmed")
                throw new Exception("Không thể hủy đơn đặt xe này");

            datXe.TrangThai = "Cancelled";
            _unitOfWork.DatXe.Update(datXe);
            _unitOfWork.SaveChanges();
        }

        public void CapNhatTrangThaiDatXe(int datXeId, string trangThai)
        {
            var datXe = _unitOfWork.DatXe.GetById(datXeId);
            if (datXe == null)
                throw new Exception("Không tìm thấy đơn đặt xe");

            datXe.TrangThai = trangThai;
            
            if (trangThai == "Completed")
            {
                datXe.NgayHoanThanh = DateTime.Now;
            }

            _unitOfWork.DatXe.Update(datXe);
            _unitOfWork.SaveChanges();
        }

        public bool KiemTraXeTrong(int xeId, DateTime ngayBatDau, DateTime ngayKetThuc, int? excludeDatXeId = null)
        {
            var query = _unitOfWork.DatXe.Find(d =>
                d.XeId == xeId &&
                (d.TrangThai == "Confirmed" || d.TrangThai == "InProgress") &&
                ((d.NgayBatDau >= ngayBatDau && d.NgayBatDau < ngayKetThuc) ||
                 (d.NgayKetThuc > ngayBatDau && d.NgayKetThuc <= ngayKetThuc) ||
                 (d.NgayBatDau <= ngayBatDau && d.NgayKetThuc >= ngayKetThuc)));

            if (excludeDatXeId.HasValue)
            {
                query = query.Where(d => d.Id != excludeDatXeId.Value);
            }

            return !query.Any();
        }

        private string GenerateMaGiaoDich()
        {
            return "GD" + DateTime.Now.ToString("yyyyMMddHHmmss") + new Random().Next(1000, 9999);
        }
    }
}
