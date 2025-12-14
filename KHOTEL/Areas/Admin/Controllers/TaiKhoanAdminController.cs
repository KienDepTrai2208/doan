using KHOTEL.Filter;
using KHOTEL.Models;
using KHOTEL.Models.Authenticaton;
using KHOTEL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KHOTEL.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TaiKhoanAdminController : Controller
    {
        private KhotelContext db;
        public TaiKhoanAdminController(KhotelContext context)
        {
            db = context;
        }


        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult QLTaiKhoan(int page = 1, int pageSize = 6)
        {
            var DSTaiKhoan = db.TaiKhoans
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            int totalTaiKhoan = db.TaiKhoans.Count();

            ViewBag.TotalPages = (int)Math.Ceiling((double)totalTaiKhoan / pageSize); ;
            ViewBag.CurrentPage = page;

            return View(DSTaiKhoan);
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult TaoTaiKhoanAdmin()
        {
            return View();
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult TaoTaiKhoanAdmin(TaiKhoan tk)
        {
            if (ModelState.IsValid)
            {
                var checkEmail = db.TaiKhoans.FirstOrDefault(x => x.Email == tk.Email);

                if (checkEmail != null)
                {
                    TempData["ErrorMessage"] = "Email này đã tồn tại!";
                    return View(tk);
                }

                db.TaiKhoans.Add(tk);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Tạo tài khoản thành công!";
                return RedirectToAction(nameof(QLTaiKhoan));
            }
            TempData["ErrorMessage"] = "Vui lòng điền đầy đủ thông tin!";
            return View(tk);
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        
        public IActionResult XoaTaiKhoanAdmin(int id, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            try
            {
                var taiKhoan = db.TaiKhoans.FirstOrDefault(x => x.UserId == id);
                if (taiKhoan == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy tài khoản cần xóa!";
                    return RedirectToAction(nameof(QLTaiKhoan));
                }

                db.TaiKhoans.Remove(taiKhoan);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Xóa tài khoản thành công!";
            }
            catch (DbUpdateException ex)
            {
                
                TempData["ErrorMessage"] =
                    "Không thể xóa tài khoản do đang được sử dụng trong dữ liệu khác!";

               
                Console.WriteLine(ex.InnerException?.Message);
            }
            catch (Exception ex)
            {
              
                TempData["ErrorMessage"] =
                    "Đã xảy ra lỗi trong quá trình xóa tài khoản!";

                Console.WriteLine(ex.Message);
            }

            return RedirectToAction(nameof(QLTaiKhoan));
        }


        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult SuaTaiKhoanAdmin(int id, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            var taiKhoan = db.TaiKhoans.FirstOrDefault(x => x.UserId == id);
            if (taiKhoan == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy tài khoản cần sửa!";
                return RedirectToAction(nameof(QLTaiKhoan));
            }

            return View(taiKhoan);
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult SuaTaiKhoanAdmin(TaiKhoan tk, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ thông tin!";
                return View(tk);
            }

            var taiKhoan = db.TaiKhoans.FirstOrDefault(x => x.UserId == tk.UserId);
            if (taiKhoan == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy tài khoản!";
                return RedirectToAction(nameof(QLTaiKhoan));
            }

            // Kiểm tra email trùng
            var checkEmail = db.TaiKhoans.FirstOrDefault(x => x.Email == tk.Email && x.UserId != tk.UserId);
            if (checkEmail != null)
            {
                TempData["ErrorMessage"] = "Email này đã được sử dụng!";
                return View(tk);
            }

            // Cập nhật thông tin
            taiKhoan.Email = tk.Email;
            taiKhoan.MatKhau = tk.MatKhau;
            taiKhoan.VaiTro = tk.VaiTro;
            taiKhoan.MaXacNhan = tk.MaXacNhan;
            taiKhoan.DaXacNhan = tk.DaXacNhan;

            db.TaiKhoans.Update(taiKhoan);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Cập nhật tài khoản thành công!";
            return RedirectToAction(nameof(QLTaiKhoan));
        }


    }
}
