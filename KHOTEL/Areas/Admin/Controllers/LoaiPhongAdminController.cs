using KHOTEL.Filter;
using KHOTEL.Models;
using KHOTEL.Models.Authenticaton;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Drawing.Printing;

namespace KHOTEL.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class LoaiPhongAdminController : Controller
    {
        private KhotelContext db;
        public LoaiPhongAdminController(KhotelContext context)
        {
            db = context;
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult QLLoaiPhong(int page = 1, int pageSize = 6)
        {
            var DSTLoaiPhong = db.LoaiPhongs
                 .Skip((page - 1) * pageSize)
                 .Take(pageSize)
                 .ToList();

            int totalLoaiPhong = db.LoaiPhongs.Count();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalLoaiPhong / pageSize); ;
            ViewBag.CurrentPage = page;

            return View(DSTLoaiPhong);
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult ThemLoaiPhong()
        {
            return View();
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult ThemLoaiPhong(LoaiPhong lp)
        {
            if (ModelState.IsValid)
            {
                var checkLoaPhong = db.LoaiPhongs.FirstOrDefault(x => x.TenLoaiPhong == lp.TenLoaiPhong);

                if (checkLoaPhong != null)
                {
                    TempData["ErrorMessage"] = "Loại Phòng này đã tồn tại!";
                    return View(lp);
                }

                db.LoaiPhongs.Add(lp);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Thêm Loại Phòng thành công!";
                return RedirectToAction(nameof(QLLoaiPhong));
            }
            TempData["ErrorMessage"] = "Vui lòng điền đầy đủ thông tin!";
            return View(lp);
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult XoaLoaiPhong(int id, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            try
            {
                var loaiPhong = db.LoaiPhongs.FirstOrDefault(x => x.LoaiPhongId == id);
                if (loaiPhong == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy loại phòng cần xóa!";
                    return RedirectToAction(nameof(QLLoaiPhong));
                }

                db.LoaiPhongs.Remove(loaiPhong);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Xóa loại phòng thành công!";
            }
            catch (DbUpdateException ex)
            {
                // Khi loại phòng đang được sử dụng bởi Phòng → lỗi FK
                TempData["ErrorMessage"] =
                    "Không thể xóa loại phòng vì đang có phòng thuộc loại này hoặc đang được sử dụng trong dữ liệu khác!";

                Console.WriteLine(ex.InnerException?.Message);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] =
                    "Đã xảy ra lỗi trong quá trình xóa loại phòng!";

                Console.WriteLine(ex.Message);
            }

            return RedirectToAction(nameof(QLLoaiPhong));
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult SuaLoaiPhong(int id, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            var loaiPhong = db.LoaiPhongs.FirstOrDefault(x => x.LoaiPhongId == id);
            if (loaiPhong == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy Loại Phòng cần sửa!";
                return RedirectToAction(nameof(QLLoaiPhong));
            }

            return View(loaiPhong);
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult SuaLoaiPhong(LoaiPhong lp, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ thông tin!";
                return View(lp);
            }

            var loaiPhong = db.LoaiPhongs.FirstOrDefault(x => x.LoaiPhongId == lp.LoaiPhongId);
            if (loaiPhong == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy Loại Phòng!";
                return RedirectToAction(nameof(QLLoaiPhong));
            }

            
            var tenLoai = db.LoaiPhongs.FirstOrDefault(x => x.TenLoaiPhong == lp.TenLoaiPhong && x.LoaiPhongId != lp.LoaiPhongId);
            if (tenLoai != null)
            {
                TempData["ErrorMessage"] = "Loại Phòng này đã tồn tại!";
                return View(lp);
            }

            
            loaiPhong.TenLoaiPhong = lp.TenLoaiPhong;

            db.LoaiPhongs.Update(loaiPhong);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Cập nhật loại Phòng thành công!";
            return RedirectToAction(nameof(QLLoaiPhong));
        }
    }
}
