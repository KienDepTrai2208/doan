using KHOTEL.Filter;
using KHOTEL.Models;
using KHOTEL.Models.Authenticaton;
using Microsoft.AspNetCore.Mvc;

namespace KHOTEL.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DichVuAdminController : Controller
    {
        private KhotelContext db;
        private readonly IWebHostEnvironment _env;

        public DichVuAdminController(KhotelContext context, IWebHostEnvironment env)
        {
            db = context;
            _env = env;
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult QLDichVu(int page = 1, int pageSize = 6)
        {
            var DSTDichVu = db.DichVus
                 .Skip((page - 1) * pageSize)
                 .Take(pageSize)
                 .ToList();

            int totalDichVu = db.DichVus.Count();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalDichVu / pageSize); ;
            ViewBag.CurrentPage = page;

            return View(DSTDichVu);
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult ThemDichVu()
        {
            return View();
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult ThemDichVu(DichVu dv, IFormFile AnhDichVu)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Vui lòng điền đầy đủ thông tin!";
                return View(dv);
            }

            var checkDichVu = db.DichVus.FirstOrDefault(x => x.TenDichVu == dv.TenDichVu);
            if (checkDichVu != null)
            {
                TempData["ErrorMessage"] = "Dịch Vụ này đã tồn tại!";
                return View(dv);
            }

            // Xử lý ảnh
            if (AnhDichVu != null && AnhDichVu.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(AnhDichVu.FileName);
                var path = Path.Combine(_env.WebRootPath, "img", "dichvu", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    AnhDichVu.CopyTo(stream);
                }

                dv.UrlAnhDichVu = "/img/dichvu/" + fileName;
            }

            db.DichVus.Add(dv);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Thêm Dịch Vụ thành công!";
            return RedirectToAction("QLDichVu");
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        public IActionResult XoaDichVu(int id, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            var dichVu = db.DichVus.FirstOrDefault(x => x.DichVuId == id);
            if (dichVu == null)
            {
                TempData["ErrorMessage"] = "Dịch Vụ không tồn tại!";
                return RedirectToAction(nameof(QLDichVu));
            }

            // Xóa ảnh trên server nếu có
            if (!string.IsNullOrEmpty(dichVu.UrlAnhDichVu))
            {
                var filePath = Path.Combine(_env.WebRootPath, dichVu.UrlAnhDichVu.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            db.DichVus.Remove(dichVu);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Xóa Dịch Vụ thành công!";
            return RedirectToAction(nameof(QLDichVu));
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult SuaDichVu(int id, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            var dichVu = db.DichVus.FirstOrDefault(x => x.DichVuId == id);
            if (dichVu == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy Dịch Vụ cần sửa!";
                return RedirectToAction(nameof(QLDichVu));
            }

            return View(dichVu);
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult SuaDichVu(DichVu dv, IFormFile AnhDichVu, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ thông tin!";
                return View(dv);
            }

            var dichVu = db.DichVus.FirstOrDefault(x => x.DichVuId == dv.DichVuId);
            if (dichVu == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy Dịch Vụ!";
                return RedirectToAction(nameof(QLDichVu));
            }

            // Kiểm tra tên dịch vụ trùng
            var tenDichVu = db.DichVus.FirstOrDefault(x => x.TenDichVu == dv.TenDichVu && x.DichVuId != dv.DichVuId);
            if (tenDichVu != null)
            {
                TempData["ErrorMessage"] = "Dịch Vụ này đã tồn tại!";
                return View(dv);
            }

            // Cập nhật thông tin
            dichVu.TenDichVu = dv.TenDichVu;
            dichVu.GiaDichVu = dv.GiaDichVu;
            dichVu.MoTaDichVu = dv.MoTaDichVu;

            // Xử lý ảnh mới (nếu có)
            if (AnhDichVu != null && AnhDichVu.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(AnhDichVu.FileName);
                var path = Path.Combine(_env.WebRootPath, "img", "dichvu", fileName);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    AnhDichVu.CopyTo(stream);
                }

                // Xóa ảnh cũ (nếu muốn)
                if (!string.IsNullOrEmpty(dichVu.UrlAnhDichVu))
                {
                    var oldPath = Path.Combine(_env.WebRootPath, dichVu.UrlAnhDichVu.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                    if (System.IO.File.Exists(oldPath))
                    {
                        System.IO.File.Delete(oldPath);
                    }
                }

                dichVu.UrlAnhDichVu = "/img/dichvu/" + fileName;
            }

            db.DichVus.Update(dichVu);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Cập nhật Dịch Vụ thành công!";
            return RedirectToAction(nameof(QLDichVu));
        }
    }
}
