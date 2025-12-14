using KHOTEL.Filter;
using KHOTEL.Models;
using KHOTEL.Models.Authenticaton;
using KHOTEL.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Net.WebRequestMethods;

namespace KHOTEL.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class PhongAdminController : Controller
    {
        private KhotelContext db;
        public PhongAdminController(KhotelContext context)
        {
            db = context;
        }


        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult QLPhong(LocPhongViewModel locPhong, int page = 1, int pageSize = 6)
        {
            
            var query = from p in db.Phongs
                        join lp in db.LoaiPhongs on p.LoaiPhongId equals lp.LoaiPhongId
                        select new PhongViewModel
                        {
                            PhongId = p.PhongId,
                            SoPhong = p.SoPhong,
                            Tang = p.Tang,
                            LoaiPhongId = lp.LoaiPhongId,
                            TenLoaiPhong = lp.TenLoaiPhong,
                            DienTich = p.DienTich,
                            GiaPhong = p.GiaPhong,
                            SoLuongNguoi = p.SoLuongNguoi,
                            HuongPhong = p.HuongPhong,
                            LoaiGiuong = p.LoaiGiuong,
                            CoSoVatChat = p.CoSoVatChat,
                            MoTaPhong = p.MoTaPhong,
                            TrangThaiPhong = p.TrangThaiPhong
                        };


            if (locPhong.LoaiPhongId.HasValue)
                query = query.Where(x => x.LoaiPhongId == locPhong.LoaiPhongId);

            if (locPhong.SoLuongNguoi.HasValue)
            {
                if (locPhong.SoLuongNguoi == 2)
                    query = query.Where(x => x.SoLuongNguoi <= 2);
                else if (locPhong.SoLuongNguoi == 4)
                    query = query.Where(x => x.SoLuongNguoi >= 3 && x.SoLuongNguoi <= 4);
                else if (locPhong.SoLuongNguoi == 5)
                    query = query.Where(x => x.SoLuongNguoi > 4);
            }

            if (locPhong.GiaMin.HasValue)
                query = query.Where(x => x.GiaPhong >= locPhong.GiaMin.Value);

            if (locPhong.GiaMax.HasValue)
                query = query.Where(x => x.GiaPhong <= locPhong.GiaMax.Value);

            if (!string.IsNullOrEmpty(locPhong.HuongPhong))
                query = query.Where(x => x.HuongPhong == locPhong.HuongPhong);

            int total = query.Count();

            var danhSachPhong = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            foreach (var p in danhSachPhong)
            {
                p.DanhSachAnh = db.AnhPhongs
                    .Where(a => a.PhongId == p.PhongId)
                    .Select(a => a.UrlAnh)
                    .ToList();
            }

            ViewBag.LocPhong = locPhong;
            ViewBag.LoaiPhongs = db.LoaiPhongs.ToList();

            
            

            //ViewBag.CurrentPage = page;
            //ViewBag.PageSize = pageSize;
            //ViewBag.TotalPages = (int)Math.Ceiling((double)soLuongPhong / pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalPages = (int)Math.Ceiling((double)total / pageSize);

            return View(danhSachPhong);

        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult ThemPhong()
        {
            ViewBag.LoaiPhongs = db.LoaiPhongs.ToList();
            return View();
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult ThemPhong(PhongViewModel model, string[] CoSoVatChat)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.LoaiPhongs = db.LoaiPhongs.ToList();
                TempData["ErrorMessage"] = "Vui lòng điền đầy đủ thông tin!";
                return View(model);
            }

            if (db.Phongs.Any(p => p.SoPhong == model.SoPhong))
            {
                ViewBag.LoaiPhongs = db.LoaiPhongs.ToList();
                TempData["ErrorMessage"] = "Số phòng đã tồn tại!";
                return View(model);
            }

            

            string coSoVatChatChuoi = CoSoVatChat != null ? string.Join(", ", CoSoVatChat) : "";

            var phong = new Phong
            {
                //PhongId = model.PhongId,
                SoPhong = model.SoPhong,
                Tang = model.Tang,
                TrangThaiPhong = "Trong",
                LoaiPhongId = model.LoaiPhongId,
                DienTich = model.DienTich,
                GiaPhong = model.GiaPhong,
                SoLuongNguoi = model.SoLuongNguoi,
                HuongPhong = model.HuongPhong,
                LoaiGiuong = model.LoaiGiuong,
                CoSoVatChat = coSoVatChatChuoi,
                MoTaPhong = model.MoTaPhong
            };


            db.Phongs.Add(phong);
            db.SaveChanges();

            if (model.AnhPhongs != null && model.AnhPhongs.Count > 0)
            {
                foreach (var file in model.AnhPhongs)
                {
                    // Lấy tên file gốc
                    var fileName = $"{phong.PhongId}_{Path.GetFileName(file.FileName)}";

                    // Tạo đường dẫn tới thư mục wwwroot/img/phong
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/phong", fileName);

                    // Lưu file vật lý vào thư mục
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    // Lưu đường dẫn ảnh vào database
                    db.AnhPhongs.Add(new AnhPhong
                    {
                        PhongId = phong.PhongId,
                        UrlAnh = "/img/phong/" + fileName
                    });
                }
                db.SaveChanges();
            }

            TempData["SuccessMessage"] = "Thêm phòng thành công!";
            return RedirectToAction(nameof(QLPhong));
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult XoaPhong(int id, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            try
            {
                var phong = db.Phongs.FirstOrDefault(p => p.PhongId == id);
                if (phong == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy phòng cần xóa!";
                    return RedirectToAction(nameof(QLPhong));
                }

                // Lấy danh sách ảnh phòng
                var anhPhongs = db.AnhPhongs.Where(a => a.PhongId == id).ToList();

                foreach (var anh in anhPhongs)
                {
                    try
                    {
                        var fullPath = Path.Combine(
                            Directory.GetCurrentDirectory(),
                            "wwwroot",
                            anh.UrlAnh.TrimStart('/')
                        );

                        if (System.IO.File.Exists(fullPath))
                        {
                            System.IO.File.Delete(fullPath);
                        }
                    }
                    catch (Exception fileEx)
                    {
                        // Không cho crash nếu lỗi xóa file
                        Console.WriteLine("Lỗi xóa file ảnh: " + fileEx.Message);
                    }

                    db.AnhPhongs.Remove(anh);
                }

                db.Phongs.Remove(phong);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Xóa phòng thành công!";
            }
            catch (DbUpdateException ex)
            {
                TempData["ErrorMessage"] =
                    "Không thể xóa phòng vì phòng đang được sử dụng trong đơn đặt hoặc dữ liệu khác!";

                Console.WriteLine(ex.InnerException?.Message);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Đã xảy ra lỗi trong quá trình xóa phòng!";
                Console.WriteLine(ex.Message);
            }

            return RedirectToAction(nameof(QLPhong));
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult SuaPhong(int id, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            var phong = (from p in db.Phongs
                         join lp in db.LoaiPhongs on p.LoaiPhongId equals lp.LoaiPhongId
                         where p.PhongId == id
                         select new PhongViewModel
                         {
                             PhongId = p.PhongId,
                             SoPhong = p.SoPhong,
                             Tang = p.Tang,
                             LoaiPhongId = lp.LoaiPhongId,
                             TenLoaiPhong = lp.TenLoaiPhong,
                             DienTich = p.DienTich,
                             GiaPhong = p.GiaPhong,
                             SoLuongNguoi = p.SoLuongNguoi,
                             HuongPhong = p.HuongPhong,
                             LoaiGiuong = p.LoaiGiuong,
                             CoSoVatChat = p.CoSoVatChat,
                             MoTaPhong = p.MoTaPhong,
                             DanhSachAnh = db.AnhPhongs
                                     .Where(a => a.PhongId == p.PhongId)
                                     .Select(a => a.UrlAnh)
                                     .ToList(),
                             TrangThaiPhong = p.TrangThaiPhong
                         }).FirstOrDefault();
            if (phong == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy phòng cần sửa!";
                return RedirectToAction(nameof(QLPhong));
            }

            phong.CoSoVatChatList = phong.CoSoVatChat?.Split(',').Select(x => x.Trim()).ToList();
            ViewBag.LoaiPhongs = db.LoaiPhongs.ToList();
            return View("SuaPhong", phong);
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult SuaPhong(PhongViewModel model, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (!ModelState.IsValid)
            {
                ViewBag.LoaiPhongs = db.LoaiPhongs.ToList();
                //TempData["ErrorMessage"] = "Vui lòng nhập đầy đủ thông tin!";
                var errors = ModelState.Values.SelectMany(v => v.Errors)
                                 .Select(e => e.ErrorMessage)
                                 .ToList();
                TempData["ErrorMessage"] = string.Join("; ", errors);
                return View(model);
            }

            var phong = db.Phongs.FirstOrDefault(p => p.PhongId == model.PhongId);
            //var chiTiet = db.ChiTietPhongs.FirstOrDefault(ct => ct.PhongId == model.PhongId);

            if (phong == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy phòng để cập nhật!";
                return RedirectToAction(nameof(QLPhong));
            }

            var phongTonTai = db.Phongs.FirstOrDefault(p => p.SoPhong == model.SoPhong && p.PhongId != model.PhongId);

            if (phongTonTai != null)
            {
                // Gán lại danh sách ảnh cũ để hiển thị lại khi báo lỗi
                model.DanhSachAnh = db.AnhPhongs
                    .Where(a => a.PhongId == model.PhongId)
                    .Select(a => a.UrlAnh)
                    .ToList();

                ViewBag.LoaiPhongs = db.LoaiPhongs.ToList();

                TempData["ErrorMessage"] = "Số phòng đã tồn tại!";
                return View("SuaPhong", model);
            }


            phong.SoPhong = model.SoPhong;
            phong.Tang = model.Tang;
            phong.TrangThaiPhong = model.TrangThaiPhong;
            phong.LoaiPhongId = model.LoaiPhongId;
            phong.DienTich = model.DienTich;
            phong.GiaPhong = model.GiaPhong;
            phong.SoLuongNguoi = model.SoLuongNguoi;
            phong.HuongPhong = model.HuongPhong;
            phong.LoaiGiuong = model.LoaiGiuong;
            phong.CoSoVatChat = (model.CoSoVatChatList != null && model.CoSoVatChatList.Any()) ? string.Join(", ", model.CoSoVatChatList) : "";
            phong.MoTaPhong = model.MoTaPhong;

            
            if (model.AnhPhongs != null && model.AnhPhongs.Count > 0)
            {
                foreach (var file in model.AnhPhongs)
                {
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                    var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/img/phong", fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    db.AnhPhongs.Add(new AnhPhong
                    {
                        PhongId = phong.PhongId,
                        UrlAnh = "/img/phong/" + fileName
                    });
                }
            }

            db.SaveChanges();

            TempData["SuccessMessage"] = "Cập nhật thông tin phòng thành công!";
            return RedirectToAction(nameof(QLPhong));
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpPost]
        public IActionResult XoaAnh(int phongId, string urlAnh)
        {
            var anh = db.AnhPhongs.FirstOrDefault(a => a.PhongId == phongId && a.UrlAnh == urlAnh);
            if (anh != null)
            {
                var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", anh.UrlAnh.TrimStart('/'));
                if (System.IO.File.Exists(fullPath))
                {
                    System.IO.File.Delete(fullPath);
                }
                db.AnhPhongs.Remove(anh);
                db.SaveChanges();
            }

            // Sau khi xóa, quay lại trang sửa phòng
            return RedirectToAction("SuaPhong", new { id = phongId });
        }

    }
}