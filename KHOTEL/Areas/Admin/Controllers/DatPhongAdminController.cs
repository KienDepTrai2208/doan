using KHOTEL.Filter;
using KHOTEL.Models;
using KHOTEL.Models.Authenticaton;
using KHOTEL.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KHOTEL.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DatPhongAdminController : Controller
    {
        private KhotelContext db;
        public DatPhongAdminController(KhotelContext context)
        {
            db = context;
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult QLDatPhong(string? trangThai, string? search, int page = 1, int pageSize = 6)
        {
            var query = from dp in db.DatPhongs
                        join p in db.Phongs on dp.PhongId equals p.PhongId
                        join kh in db.KhachHangs on dp.KhachHangId equals kh.KhachHangId
                        join tk in db.TaiKhoans on kh.UserId equals tk.UserId
                        //orderby dp.NgayDat descending
                        select new DatPhongViewModel
                        {
                            DatPhongId = dp.DatPhongId,
                            SoPhong = p.SoPhong,
                            Tang = p.Tang,
                            HoTen = kh.HoTen,
                            NgayDat = dp.NgayDat,
                            NgayNhan = dp.NgayNhan,
                            NgayTra = dp.NgayTra,
                            GhiChu = dp.GhiChu,
                            TongTienDatPhong = dp.TongTienDatPhong,
                            TrangThaiThanhToanDatPhong = dp.TrangThaiThanhToanDatPhong,
                            TrangThaiDatPhong = dp.TrangThaiDatPhong,
                            TrangThaiHoanTien = dp.TrangThaiHoanTien
                            
                        };


            if (!string.IsNullOrEmpty(trangThai))
            {
                query = query.Where(dp => dp.TrangThaiDatPhong == trangThai);
            }

            if (!string.IsNullOrEmpty(search))
            {
                string keyword = search.Trim().ToLower();
                query = query.Where(dp =>
                    dp.HoTen.ToLower().Contains(keyword) ||
                    dp.SoPhong.ToLower().Contains(keyword) ||
                    dp.DatPhongId.ToString().Contains(keyword)
                );
            }

            var totalCount = query.Count();

            var DSDatPhong = query
                    .OrderByDescending(dp => dp.NgayDat)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

            

            if (!DSDatPhong.Any())
            {
                ViewBag.ThongBao = "Không có dữ liệu nào";
            }

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.TrangThai = trangThai;
            ViewBag.Search = search;

            return View(DSDatPhong);
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult ChiTietDatPhong(int id, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            var chiTietdatPhong = (from dp in db.DatPhongs
                                   join kh in db.KhachHangs on dp.KhachHangId equals kh.KhachHangId
                                   join tk in db.TaiKhoans on kh.UserId equals tk.UserId
                                   join p in db.Phongs on dp.PhongId equals p.PhongId
                                   join lp in db.LoaiPhongs on p.LoaiPhongId equals lp.LoaiPhongId
                                   where dp.DatPhongId == id
                                   select new DatPhongViewModel
                                   {
                                       DatPhongId = dp.DatPhongId,
                                       NgayDat = dp.NgayDat,
                                       NgayNhan = dp.NgayNhan,
                                       NgayTra = dp.NgayTra,
                                       TrangThaiDatPhong = dp.TrangThaiDatPhong,
                                       GhiChu = dp.GhiChu,
                                       TongTienDatPhong = dp.TongTienDatPhong,

                                       // Thông tin phòng
                                       PhongId = p.PhongId,
                                       LoaiPhongId = lp.LoaiPhongId,
                                       TenLoaiPhong = lp.TenLoaiPhong,
                                       SoPhong = p.SoPhong,
                                       Tang = p.Tang,
                                       SoLuongNguoi = p.SoLuongNguoi,
                                       GiaPhong = p.GiaPhong,

                                       // Thông tin khách
                                       UserId = tk.UserId,
                                       KhachHangId = kh.KhachHangId,
                                       HoTen = kh.HoTen,
                                       Cccd = kh.Cccd,
                                       NgaySinh = kh.NgaySinh,
                                       GioiTinh = kh.GioiTinh,
                                       SoDienThoai = kh.SoDienThoai,
                                       DiaChi = kh.DiaChi

                                   }).FirstOrDefault();

            if (chiTietdatPhong == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin đặt phòng!";
                return RedirectToAction("QLDatPhong");
            }

            return View(chiTietdatPhong);
        }


        [HttpPost]
        [Authentication]
        [RoleAuthorize("Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult CapNhatTrangThai(int DatPhongId, string TrangThaiMoi, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            var datPhong = db.DatPhongs.FirstOrDefault(dp => dp.DatPhongId == DatPhongId);
            if (datPhong == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin đặt phòng!";
                return RedirectToAction("QLDatPhong");
            }

            if (datPhong.TrangThaiDatPhong == "HoanThanh" || datPhong.TrangThaiDatPhong == "Huy")
            {
                TempData["ErrorMessage"] = "Đơn này đã hoàn thành hoặc hủy, không thể cập nhật trạng thái!";
                return RedirectToAction("QLDatPhong");
            }

            if (!string.IsNullOrEmpty(TrangThaiMoi))
            {
                datPhong.TrangThaiDatPhong = TrangThaiMoi;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Cập nhật trạng thái thành công!";
            }

            return RedirectToAction("QLDatPhong");
        }

    }
}
