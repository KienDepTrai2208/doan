using KHOTEL.Models;
using KHOTEL.Services;
using Microsoft.AspNetCore.Mvc;

namespace KHOTEL.Controllers
{
    public class AccessController : Controller
    {
        private string? VaiTroTK
        { get; set; }

        KhotelContext db = new KhotelContext();
        private readonly MailService _mailService;
        public AccessController(KhotelContext context, MailService mailService)
        {
            db = context;
            _mailService = mailService;
        }

        [HttpGet]
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult DangNhap()
        {
            if (HttpContext.Session.GetString("UserName") == null)
            {
                return View();
            }
            else
            {
                if (VaiTroTK == "KhachHang")
                {

                    return RedirectToAction("TrangChu", "TrangChu");
                }
                else
                {
                    return Redirect("/admin");
                }

            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DangNhap(TaiKhoan taiKhoan)
        {
            if (HttpContext.Session.GetString("UserName") == null)
            {
                var u = db.TaiKhoans.Where(x => x.Email.Equals(taiKhoan.Email) && x.MatKhau.Equals(taiKhoan.MatKhau)).FirstOrDefault();

                if (u == null)
                {
                    TempData["ErrorMessage"] = "Tên người dùng hoặc mật khẩu không đúng!";
                    return RedirectToAction("DangNhap", "Access");
                }

                if (!u.DaXacNhan)
                {

                    Random rd = new Random();
                    string ma = rd.Next(100000, 999999).ToString();
                    HttpContext.Session.SetString("EmailDangKy", u.Email);
                    HttpContext.Session.SetString("MaXacNhan", ma);

                    _mailService.SendMail(u.Email, "Mã xác nhận của bạn", $"<p>Xin chào <b>{u.Email}</b>,</p><p>Mã xác minh của bạn là: <b>{ma}</b></p>");

                    TempData["ErrorMessage"] = "Tài khoản chưa được xác minh. Mã xác nhận đã được gửi đến email của bạn.";
                    return RedirectToAction("XacNhanMail", "TaiKhoan");
                }

                HttpContext.Session.SetInt32("UserId", u.UserId);
                HttpContext.Session.SetString("UserName", u.Email);
                HttpContext.Session.SetString("VaiTro", u.VaiTro);

                if (u.VaiTro == "KhachHang")
                {
                    VaiTroTK = "KhachHang";
                    TempData["SuccessMessage"] = "Đăng nhập thành công!";
                    return RedirectToAction("TrangChu", "TrangChu");
                }
                else
                {

                    VaiTroTK = "Admin";
                    TempData["SuccessMessage"] = "Đăng nhập thành công!";
                    return Redirect("/admin");
                }

            }
            return View();
        }

        
        public IActionResult DangXuat()
        {
            HttpContext.Session.Clear();
            HttpContext.Session.Remove("UserName");
            TempData["SuccessMessage"] = "Đã Đăng Xuất!";
            return RedirectToAction("DangNhap", "Access");
        }
    }
}
