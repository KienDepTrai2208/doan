using KHOTEL.Filter;
using KHOTEL.Models;
using KHOTEL.Models.Authenticaton;
using Microsoft.AspNetCore.Mvc;

namespace KHOTEL.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DanhGiaAdminController : Controller
    {
        private KhotelContext db;
        public DanhGiaAdminController(KhotelContext context)
        {
            db = context;
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]

        public IActionResult QLDanhGia(int page = 1, int pageSize = 6)
        {
            var DsDanhGia = db.DanhGia
                .OrderByDescending(d => d.NgayDanhGia)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            int totalDanhGia = db.DanhGia.Count();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalDanhGia / pageSize); ;
            ViewBag.CurrentPage = page;

            return View(DsDanhGia);
        }


        [Authentication]
        [RoleAuthorize("Admin")]
        public IActionResult XoaDanhGiaAdmin(int id, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            var danhGia = db.DanhGia.FirstOrDefault(x => x.DanhGiaId == id);
            if (danhGia == null)
            {
                return NotFound();
            }

            db.DanhGia.Remove(danhGia);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Xóa đánh giá thành công!";
            return RedirectToAction(nameof(QLDanhGia));
        }
    }
}
