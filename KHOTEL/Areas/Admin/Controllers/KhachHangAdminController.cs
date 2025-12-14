using KHOTEL.Filter;
using KHOTEL.Models;
using KHOTEL.Models.Authenticaton;
using Microsoft.AspNetCore.Mvc;
using System.Drawing.Printing;

namespace KHOTEL.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class KhachHangAdminController : Controller
    {
        private KhotelContext db;
        public KhachHangAdminController(KhotelContext context)
        {
            db = context;
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult QLKhachHang(int page = 1, int pageSize = 6)
        {
            var DSKhachHang = db.KhachHangs
                 .Skip((page - 1) * pageSize)
                 .Take(pageSize)
                 .ToList();

            int totalKhachHang = db.KhachHangs.Count();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalKhachHang / pageSize); ;
            ViewBag.CurrentPage = page;

            return View(DSKhachHang);
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult SuaKhachHang(int id, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            var khachHang = db.KhachHangs.FirstOrDefault(x => x.KhachHangId == id);
            if (khachHang == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy khách hàng cần sửa!";
                return RedirectToAction(nameof(QLKhachHang));
            }

            return View(khachHang);
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult SuaKhachHang(KhachHang kh, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ thông tin!";
                return View(kh);
            }

            var khachHang = db.KhachHangs.FirstOrDefault(x => x.KhachHangId == kh.KhachHangId);
            if (khachHang == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy khách hàng!";
                return RedirectToAction(nameof(QLKhachHang));
            }



            // Cập nhật thông tin
            khachHang.HoTen = kh.HoTen;
            khachHang.Cccd = kh.Cccd;
            khachHang.NgaySinh = kh.NgaySinh;
            khachHang.GioiTinh = kh.GioiTinh;
            khachHang.SoDienThoai = kh.SoDienThoai;
            khachHang.DiaChi = kh.DiaChi;

            db.KhachHangs.Update(khachHang);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Cập nhật khách hàng thành công!";
            return RedirectToAction(nameof(QLKhachHang));
        }
    }
}
