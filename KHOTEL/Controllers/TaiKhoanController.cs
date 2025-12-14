using KHOTEL.Models;
using KHOTEL.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Mail;

namespace KHOTEL.Controllers
{
    public class TaiKhoanController : Controller
    {
        private readonly MailService _mailService;
        private KhotelContext db;
        public TaiKhoanController(KhotelContext context, MailService mailService)
        {
            db = context;
            _mailService = mailService;
        }

        [HttpGet]
        public IActionResult TaoTaiKhoan()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult TaoTaiKhoan([Bind("Email, MatKhau")] TaiKhoan tk)
        {
            if (ModelState.IsValid)
            {
                if (db.TaiKhoans.Any(t => t.Email == tk.Email))
                {
                    TempData["ErrorMessage"] = "Email này đã tồn tại!";
                    return View(tk);
                }

                Random rd = new Random();
                string ma = rd.Next(100000, 999999).ToString();

                HttpContext.Session.SetString("EmailDangKy", tk.Email);
                HttpContext.Session.SetString("MatKhau", tk.MatKhau);
                HttpContext.Session.SetString("MaXacNhan", ma);

                _mailService.SendMail(tk.Email, "Mã xác nhận của bạn", $"<p>Xin chào <b>{tk.Email}</b>,</p><p>Mã xác minh của bạn là: <b>{ma}</b></p>");
                TempData["ThongBao"] = "Vui lòng xác minh tài khoản của bạn";
                return RedirectToAction("XacNhanMail");


            }
            TempData["ErrorMessage"] = "Vui lòng điền đầy đủ thông tin!";
            return View(tk);
        }

        [HttpGet]
        public ActionResult XacNhanMail()
        {
            var email = HttpContext.Session.GetString("EmailDangKy");
            ViewBag.Email = email;
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult XacNhanMail(string maXacNhan)
        {
            var email = HttpContext.Session.GetString("EmailDangKy");
            ViewBag.Email = email;
            var maXacNhanSession = HttpContext.Session.GetString("MaXacNhan");

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(maXacNhanSession))
            {
                TempData["ErrorMessage"] = "Không tìm thấy email đăng ký. Vui lòng đăng ký lại.";
                return View();
            }

            var taiKhoan = db.TaiKhoans.FirstOrDefault(t => t.Email == email);

            if (taiKhoan == null)
            {
                var matKhau = HttpContext.Session.GetString("MatKhau");

                if (maXacNhan == maXacNhanSession)
                {
                    var tk = new TaiKhoan
                    {
                        Email = email,
                        MatKhau = matKhau,
                        VaiTro = "KhachHang",
                        DaXacNhan = true
                    };
                    db.TaiKhoans.Add(tk);
                    db.SaveChanges();

                    HttpContext.Session.Clear();

                    TempData["SuccessMessage"] = "Xác nhận thành công! Bạn có thể đăng nhập.";
                    return RedirectToAction("DangNhap", "Access");
                }
                else
                {
                    TempData["ErrorMessage"] = "Mã xác nhận không đúng.";
                    return View();
                }
            }
            else
            {
                if (maXacNhan == maXacNhanSession)
                {
                    taiKhoan.DaXacNhan = true;
                    db.SaveChanges();

                    HttpContext.Session.Clear();
                    TempData["SuccessMessage"] = "Xác nhận thành công! Vui lòng đăng nhập lại.";
                    return RedirectToAction("DangNhap", "Access");
                }
                else
                {
                    TempData["ErrorMessage"] = "Mã xác nhận không đúng.";
                    return View();
                }
            }
        }
    }
}
