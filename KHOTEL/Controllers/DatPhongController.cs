using KHOTEL.Filter;
using KHOTEL.Models;
using KHOTEL.Models.Authenticaton;
using KHOTEL.ViewModel;
using KHOTEL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace KHOTEL.Controllers
{
    public class DatPhongController : Controller
    {
        private KhotelContext db;

        public DatPhongController(KhotelContext context)
        {
            db = context;
        }

        [Authentication]
        [RoleAuthorize("KhachHang")]
        [HttpGet]
        public IActionResult DatPhong(int phongId)
        {
            int userId = Convert.ToInt32(HttpContext.Session.GetInt32("UserId"));

            
            var khachHang = db.KhachHangs.FirstOrDefault(k => k.UserId == userId);
            if (khachHang == null)
            {
                TempData["ThongBao"] = "Vui lòng nhập thông tin cá nhân trước khi đặt phòng.";
                return RedirectToAction("ThongTinCaNhan", "CuaToi");
            }

            
            var phong = (
                from p in db.Phongs
                join lp in db.LoaiPhongs on p.LoaiPhongId equals lp.LoaiPhongId
                where p.PhongId == phongId
                select new
                {
                    p.PhongId,
                    p.SoPhong,
                    p.Tang,
                    lp.TenLoaiPhong,
                    p.SoLuongNguoi,
                    p.GiaPhong
                }
            ).FirstOrDefault();

            if (phong == null)
                return NotFound();

            var datPhongViewModel = new DatPhongViewModel
            {
                PhongId = phong.PhongId,
                SoPhong = phong.SoPhong,
                Tang = phong.Tang,
                TenLoaiPhong = phong.TenLoaiPhong,
                SoLuongNguoi = phong.SoLuongNguoi,
                GiaPhong = phong.GiaPhong,
                HoTen = khachHang.HoTen,
                Cccd = khachHang.Cccd,
                NgaySinh = khachHang.NgaySinh,
                GioiTinh = khachHang.GioiTinh,
                SoDienThoai = khachHang.SoDienThoai,
                DiaChi = khachHang.DiaChi
            };

            var ngayDaDat = db.DatPhongs
                .Where(dp =>
                    dp.PhongId == phongId &&
                    dp.TrangThaiDatPhong != "Huy" &&
                    dp.TrangThaiDatPhong != "HoanThanh")
                .Select(dp => new
                {
                    dp.NgayNhan,
                    dp.NgayTra
                })
                .ToList();

            ViewBag.NgayDaDat = ngayDaDat;

            return View(datPhongViewModel);
        }

        
        [Authentication]
        [RoleAuthorize("KhachHang")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DatPhong(DatPhongViewModel model)
        {
            int userId = Convert.ToInt32(HttpContext.Session.GetInt32("UserId"));

            var khachHang = db.KhachHangs.FirstOrDefault(k => k.UserId == userId);
            if (khachHang == null)
            {
                TempData["ThongBao"] = "Vui lòng nhập thông tin cá nhân trước khi đặt phòng.";
                return RedirectToAction("ThongTinCaNhan", "CuaToi");
            }

            if (model.NgayTra <= model.NgayNhan)
            {
                ViewBag.ThongBao = "Ngày trả phòng phải sau ngày nhận phòng!";
                model = LayThongTinDatPhong(model, khachHang);
                return View(model);
            }

            if (model.NgayNhan.Date < DateTime.Now.Date)
            {
                ViewBag.ThongBao = "Ngày nhận phòng phải từ hôm nay trở đi!";
                model = LayThongTinDatPhong(model, khachHang);
                return View(model);
            }

            
            bool phongDaDat = db.DatPhongs.Any(dp =>
                dp.PhongId == model.PhongId &&
                dp.TrangThaiDatPhong != "Huy" &&
                dp.TrangThaiDatPhong != "HoanThanh" &&
                (
                    (model.NgayNhan >= dp.NgayNhan && model.NgayNhan < dp.NgayTra) ||
                    (model.NgayTra > dp.NgayNhan && model.NgayTra <= dp.NgayTra) ||
                    (model.NgayNhan <= dp.NgayNhan && model.NgayTra >= dp.NgayTra)
                )
            );

            if (phongDaDat)
            {
                ViewBag.ThongBao = "Phòng này đã được đặt trong thời gian bạn chọn!";
                model = LayThongTinDatPhong(model, khachHang);
                return View(model);
            }

            int soNgay = (model.NgayTra - model.NgayNhan).Days;
            decimal tongTien = soNgay * model.GiaPhong;

            var datPhong = new DatPhong
            {
                KhachHangId = khachHang.KhachHangId,
                PhongId = model.PhongId,
                NgayDat = DateTime.Now,
                NgayNhan = model.NgayNhan,
                NgayTra = model.NgayTra,
                GhiChu = model.GhiChu,
                TrangThaiDatPhong = "ChoXacNhan",
                TongTienDatPhong = tongTien
            };

            try
            {
                db.DatPhongs.Add(datPhong);
                db.SaveChanges();
                if (model.PhuongThucThanhToan == "TienMat")
                {
                    TempData["ThongBao"] =
                        "Đặt phòng thành công! Vui lòng thanh toán khi nhận phòng.";
                    return RedirectToAction("TrangThaiDatPhong", "CuaToi");
                }

               
                var hoaDon = new HoaDon
                {
                    KhachHangId = khachHang.KhachHangId,
                    NgayLap = DateTime.Now,
                    TongTienHoaDon = tongTien,
                    TrangThaiHoaDon = "ChuaThanhToan"
                };

                db.HoaDons.Add(hoaDon);
                db.SaveChanges();

                var hoaDonDP = new HoaDonDatPhong
                {
                    HoaDonId = hoaDon.HoaDonId,
                    DatPhongId = datPhong.DatPhongId
                };

                db.HoaDonDatPhongs.Add(hoaDonDP);
                db.SaveChanges();

                TempData["ThongBao"] = "Vui lòng thanh toán để hoàn tất đặt phòng.";
                return RedirectToAction(
                    "ThanhToan",
                    "ThanhToan",
                    new { datPhongId = datPhong.DatPhongId }
                );
            }
            catch
            {
                TempData["ErrorMessage"] =
                    "Có lỗi xảy ra khi tạo đặt phòng. Vui lòng thử lại.";
                return RedirectToAction("DatPhong", new { phongId = model.PhongId });
            }
        }

        [Authentication]
        [RoleAuthorize("KhachHang")]
        private DatPhongViewModel LayThongTinDatPhong(DatPhongViewModel model,KhachHang kh)
        {
            model.HoTen = kh.HoTen;
            model.Cccd = kh.Cccd;
            model.NgaySinh = kh.NgaySinh;
            model.GioiTinh = kh.GioiTinh;
            model.SoDienThoai = kh.SoDienThoai;
            model.DiaChi = kh.DiaChi;

            var phong = (
                from p in db.Phongs
                join lp in db.LoaiPhongs on p.LoaiPhongId equals lp.LoaiPhongId
                where p.PhongId == model.PhongId
                select new
                {
                    p.SoPhong,
                    p.Tang,
                    lp.TenLoaiPhong,
                    p.SoLuongNguoi,
                    p.GiaPhong
                }
            ).FirstOrDefault();

            if (phong != null)
            {
                model.SoPhong = phong.SoPhong;
                model.Tang = phong.Tang;
                model.TenLoaiPhong = phong.TenLoaiPhong;
                model.SoLuongNguoi = phong.SoLuongNguoi;
                model.GiaPhong = phong.GiaPhong;
            }

            return model;
        }
    }
}