using KHOTEL.Filter;
using KHOTEL.Models;
using KHOTEL.Models.Authenticaton;
using KHOTEL.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Diagnostics;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace KHOTEL.Controllers
{
    public class CuaToiController : Controller
    {
        private readonly KhotelContext db;

        public CuaToiController(KhotelContext context)
        {
            db = context;
        }

        [Authentication]
        [RoleAuthorize("KhachHang")]
        public IActionResult ThongTinCaNhan()
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            if (userId == null)
            {
                return RedirectToAction("DangNhap", "Access"); 
            }

            var khachHang = db.KhachHangs
                .FirstOrDefault(kh => kh.UserId == userId);

            if (khachHang == null)
            {
                khachHang = new KhachHang
                {
                    UserId = userId.Value
                };
            }

            return View(khachHang);
        }

        [Authentication]
        [RoleAuthorize("KhachHang")]
        [HttpPost]
        public IActionResult LuuThongTin(KhachHang model)
        {
            if (ModelState.IsValid)
            {
                var khachHang = db.KhachHangs.FirstOrDefault(k => k.UserId == model.UserId);
                if (khachHang == null)
                {
                    // Nếu chưa có thì thêm mới
                    db.KhachHangs.Add(model);
                }
                else
                {
                    // Nếu đã có thì cập nhật
                    khachHang.HoTen = model.HoTen;
                    khachHang.Cccd = model.Cccd;
                    khachHang.NgaySinh = model.NgaySinh;
                    khachHang.GioiTinh = model.GioiTinh;
                    khachHang.SoDienThoai = model.SoDienThoai;
                    khachHang.DiaChi = model.DiaChi;
                }

                db.SaveChanges();
                return RedirectToAction("ThongTinCaNhan");
            }

            return View("ThongTinCaNhan", model);
        }

        [Authentication]
        [RoleAuthorize("KhachHang")]
        [HttpGet]
        public IActionResult SuaThongTin(int id)
        {
            var khachHang = db.KhachHangs.FirstOrDefault(kh => kh.KhachHangId == id);
            if (khachHang == null)
            {
                return NotFound();
            }
            return View(khachHang);
        }

        [Authentication]
        [RoleAuthorize("KhachHang")]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public IActionResult SuaThongTin(KhachHang model)
        {
            if (ModelState.IsValid)
            {
                var kh = db.KhachHangs.FirstOrDefault(k => k.KhachHangId == model.KhachHangId);
                if (kh != null)
                {
                    kh.HoTen = model.HoTen;
                    kh.Cccd = model.Cccd;
                    kh.NgaySinh = model.NgaySinh;
                    kh.GioiTinh = model.GioiTinh;
                    kh.SoDienThoai = model.SoDienThoai;
                    kh.DiaChi = model.DiaChi;

                    db.SaveChanges();
                    return RedirectToAction("ThongTinCaNhan");
                }
            }
            return View(model);
        }

        [Authentication]
        [RoleAuthorize("KhachHang")]
        [HttpGet]
        public IActionResult DonDatPhong(string? trangThai, string? search, int page = 1, int pageSize = 6)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");

            //int? khachHangId = HttpContext.Session.GetInt32("KhachHangId");

            var khachHang = db.KhachHangs.FirstOrDefault(k => k.UserId == userId);

            if (khachHang == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin đặt phòng!";
                return RedirectToAction("ThongTinCaNhan", "CuaToi");
            }


            var query = from dp in db.DatPhongs
                        join kh in db.KhachHangs on dp.KhachHangId equals kh.KhachHangId
                        join p in db.Phongs on dp.PhongId equals p.PhongId
                        join lp in db.LoaiPhongs on p.LoaiPhongId equals lp.LoaiPhongId
                        //join hddp in db.HoaDonDatPhongs on dp.DatPhongId equals hddp.DatPhongId
                        //join hd in db.HoaDons on hddp.HoaDonId equals hd.HoaDonId
                        //join tt in db.ThanhToans on hd.HoaDonId equals tt.HoaDonId
                        where dp.KhachHangId == khachHang.KhachHangId
                        //orderby dp.NgayDat descending
                        select new DatPhongViewModel
                        {
                            DatPhongId = dp.DatPhongId,
                            NgayDat = dp.NgayDat,
                            NgayNhan = dp.NgayNhan,
                            NgayTra = dp.NgayTra,
                            TrangThaiDatPhong = dp.TrangThaiDatPhong,
                            TrangThaiThanhToanDatPhong = dp.TrangThaiThanhToanDatPhong,
                            GhiChu = dp.GhiChu,
                            TongTienDatPhong = dp.TongTienDatPhong,

                            PhongId = p.PhongId,
                            LoaiPhongId = lp.LoaiPhongId,
                            TenLoaiPhong = lp.TenLoaiPhong,
                            SoPhong = p.SoPhong,
                            Tang = p.Tang,
                            SoLuongNguoi = p.SoLuongNguoi,
                            GiaPhong = p.GiaPhong,

                            
                            KhachHangId = kh.KhachHangId,
                            HoTen = kh.HoTen,
                            Cccd = kh.Cccd,
                            NgaySinh = kh.NgaySinh,
                            GioiTinh = kh.GioiTinh,
                            SoDienThoai = kh.SoDienThoai,
                            DiaChi = kh.DiaChi,

                            TrangThaiHoanTien = dp.TrangThaiHoanTien,

                            //HoaDonId = tt.HoaDonId,
                            //PhuongThucThanhToan = tt.PhuongThucThanhToan,
                            //TrangThaiThanhToan = tt.TrangThaiThanhToan,
                            //NgayThanhToan = tt.NgayThanhToan,
                            //SoTienThanhToan = tt.SoTienThanhToan,

                            DaDanhGia = db.DanhGia.Any(g => g.DatPhongId == dp.DatPhongId)
                        };

            if (!string.IsNullOrEmpty(trangThai))
            {
                query = query.Where(dp => dp.TrangThaiDatPhong == trangThai);
            }

            if (!string.IsNullOrEmpty(search))
            {
                string keyword = search.Trim().ToLower();
                query = query.Where(dp =>
                    dp.SoPhong.ToLower().Contains(keyword) ||
                    dp.DatPhongId.ToString().Contains(keyword)
                //dp.PhuongThucThanhToan.ToLower().Contains(keyword)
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
                ViewBag.ThongBao = "Không có dữ liệu nào.";
            }

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.TrangThai = trangThai;
            ViewBag.Search = search;

            return View(DSDatPhong);
        }

        [Authentication]
        [RoleAuthorize("KhachHang")]
        [HttpGet]
        public IActionResult HuyVaHoanTien(int id)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("DangNhap", "Access");

            var khachHang = db.KhachHangs.FirstOrDefault(k => k.UserId == userId);
            if (khachHang == null)
                return NotFound();

            var datPhong = db.DatPhongs.FirstOrDefault(dp =>
                dp.DatPhongId == id &&
                dp.KhachHangId == khachHang.KhachHangId &&
                dp.TrangThaiThanhToanDatPhong == "DaThanhToan");

            if (datPhong == null)
            {
                TempData["ErrorMessage"] = "Không thể hoàn tiền cho đơn này.";
                return RedirectToAction("DonDatPhong");
            }

            int soNgayTruocNhan = (datPhong.NgayNhan.Date - DateTime.Now.Date).Days;
            decimal soTienDuocHoan = datPhong.TongTienDatPhong;
            int phanTramHoan = 0;

            if (soNgayTruocNhan >= 7)
            {
                soTienDuocHoan *= 1.0m;
                phanTramHoan = 100;
            }
            else if (soNgayTruocNhan >= 3)
            {
                soTienDuocHoan *= 0.7m;
                phanTramHoan = 70;
            }
            else if (soNgayTruocNhan >= 1)
            {
                soTienDuocHoan *= 0.3m;
                phanTramHoan = 30;
            }
            else
            {
                soTienDuocHoan = 0;
                phanTramHoan = 0;
            }

            var vm = new HuyHoanTienViewModel
            {
                DatPhongId = datPhong.DatPhongId,
                KhachHangId = khachHang.KhachHangId,
                SoTienDaThanhToan = datPhong.TongTienDatPhong,
                SoTienDuocHoan = soTienDuocHoan,
                PhanTramHoan = phanTramHoan,
                SoNgayTruocNhan = soNgayTruocNhan
            };

            return View(vm);
        }

        [Authentication]
        [RoleAuthorize("KhachHang")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult HuyVaHoanTien(HuyHoanTienViewModel model)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("DangNhap", "Access");

            var khachHang = db.KhachHangs.FirstOrDefault(k => k.UserId == userId);
            if (khachHang == null)
                return NotFound();

            var datPhong = db.DatPhongs.FirstOrDefault(dp =>
                dp.DatPhongId == model.DatPhongId &&
                dp.KhachHangId == khachHang.KhachHangId);

            if (datPhong == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đơn đặt phòng.";
                return RedirectToAction("DonDatPhong");
            }

            using var tran = db.Database.BeginTransaction();
            try
            {
                
                var nganHang = new ThongTinNganHangHoanTien
                {
                    KhachHangId = khachHang.KhachHangId,
                    TenNganHang = model.TenNganHang,
                    SoTaiKhoan = model.SoTaiKhoan,
                    TenChuTaiKhoan = model.TenChuTaiKhoan
                };
                db.ThongTinNganHangHoanTiens.Add(nganHang);
                db.SaveChanges();

                
                var yeuCau = new YeuCauHoanTien
                {
                    DatPhongId = datPhong.DatPhongId,
                    KhachHangId = khachHang.KhachHangId,
                    ThongTinNganHangId = nganHang.ThongTinNganHangId,
                    LyDoHuy = model.LyDoHuy,
                    SoTienDaThanhToan = model.SoTienDaThanhToan,
                    SoTienDuocHoan = model.SoTienDuocHoan,
                    TrangThaiYeuCau = "ChoDuyet"
                };
                db.YeuCauHoanTiens.Add(yeuCau);

                
                datPhong.TrangThaiDatPhong = "Huy";
                datPhong.TrangThaiHoanTien = "ChoDuyet";

                db.SaveChanges();
                tran.Commit();

                TempData["SuccessMessage"] = "Gửi yêu cầu hủy & hoàn tiền thành công. Chờ admin xét duyệt và hoàn tiền";
                return RedirectToAction("DonDatPhong");
            }
            catch
            {
                tran.Rollback();
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi gửi yêu cầu hoàn tiền.";
                return RedirectToAction("DonDatPhong");
            }
        }

        [Authentication]
        [RoleAuthorize("KhachHang")]
        [HttpGet]
        public IActionResult ChiTietDatPhong(int id)
        {

            var chiTietdatPhong = (from dp in db.DatPhongs
                                   join kh in db.KhachHangs on dp.KhachHangId equals kh.KhachHangId
                                   join p in db.Phongs on dp.PhongId equals p.PhongId
                                   join lp in db.LoaiPhongs on p.LoaiPhongId equals lp.LoaiPhongId
                                   //join hddp in db.HoaDonDatPhongs on dp.DatPhongId equals hddp.DatPhongId
                                   //join hd in db.HoaDons on hddp.HoaDonId equals hd.HoaDonId
                                   //join tt in db.ThanhToans on hd.HoaDonId equals tt.HoaDonId
                                   where dp.DatPhongId == id
                                   select new DatPhongViewModel
                                   {
                                       DatPhongId = dp.DatPhongId,
                                       NgayDat = dp.NgayDat,
                                       NgayNhan = dp.NgayNhan,
                                       NgayTra = dp.NgayTra,
                                       TrangThaiDatPhong = dp.TrangThaiDatPhong,
                                       TrangThaiThanhToanDatPhong = dp.TrangThaiThanhToanDatPhong,
                                       GhiChu = dp.GhiChu,
                                       TongTienDatPhong = dp.TongTienDatPhong,

                                       PhongId = p.PhongId,
                                       LoaiPhongId = lp.LoaiPhongId,
                                       TenLoaiPhong = lp.TenLoaiPhong,
                                       SoPhong = p.SoPhong,
                                       Tang = p.Tang,
                                       SoLuongNguoi = p.SoLuongNguoi,
                                       GiaPhong = p.GiaPhong,

                                       KhachHangId = kh.KhachHangId,
                                       HoTen = kh.HoTen,
                                       Cccd = kh.Cccd,
                                       NgaySinh = kh.NgaySinh,
                                       GioiTinh = kh.GioiTinh,
                                       SoDienThoai = kh.SoDienThoai,
                                       DiaChi = kh.DiaChi,

                                       //HoaDonId = tt.HoaDonId,
                                       //PhuongThucThanhToan = tt.PhuongThucThanhToan,
                                       //TrangThaiThanhToan = tt.TrangThaiThanhToan,
                                       //NgayThanhToan = tt.NgayThanhToan,
                                       //SoTienThanhToan = tt.SoTienThanhToan

                                   }).FirstOrDefault();

            if (chiTietdatPhong == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin đặt phòng!";
                return RedirectToAction("DonDatPhong", "CuaToi");
            }

            return View(chiTietdatPhong);
        }

        [Authentication]
        [RoleAuthorize("KhachHang")]
        [HttpGet]

        public IActionResult DanhGia(int datPhongId)
        {

            var datPhong = db.DatPhongs.FirstOrDefault(d => d.DatPhongId == datPhongId);
            if (datPhong == null) return NotFound();

            if (datPhong == null)
                return NotFound("Không tìm thấy đặt phòng");

            
            if (datPhong.TrangThaiDatPhong != "HoanThanh")
                return BadRequest("Chỉ được đánh giá sau khi hoàn thành đặt phòng.");

            
            bool daDanhGia = db.DanhGia.Any(x => x.DatPhongId == datPhongId);
            if (daDanhGia)
                return BadRequest("Bạn đã đánh giá phòng này rồi!");

            var vm = new DanhGium
            {
                DatPhongId = datPhongId,
                KhachHangId = datPhong.KhachHangId,
                Diem = 5
            };

            ViewBag.DatPhongId = datPhongId;
            return View(vm);

        }

        [Authentication]
        [RoleAuthorize("KhachHang")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DanhGia(DanhGium model)
        {
           
            if (!ModelState.IsValid)
            {
                ViewBag.DatPhongId = model.DatPhongId;
                TempData["ErrorMessage"] = "Hãy nhập đủ thông tin!";
                return View(model);
            }

          
            if (db.DanhGia.Any(d => d.DatPhongId == model.DatPhongId))
            {
                ViewBag.DatPhongId = model.DatPhongId;
                TempData["ErrorMessage"] = "Bạn đã đánh giá đơn đặt phòng này rồi!";
                return View(model);
            }

           
            var danhGia = new DanhGium
            {
                DatPhongId = model.DatPhongId,
                KhachHangId = model.KhachHangId,
                Diem = model.Diem,
                BinhLuan = model.BinhLuan,
                NgayDanhGia = DateTime.Now
            };

            db.DanhGia.Add(danhGia);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Đánh giá thành công!";
            return RedirectToAction("DonDatPhong", "CuaToi");
        }

        [Authentication]
        [RoleAuthorize("KhachHang")]
        [HttpGet]
        public IActionResult ChiTietHoaDon(int id)
        {

            var chiTietHoaDon = (from dp in db.DatPhongs
                                   join kh in db.KhachHangs on dp.KhachHangId equals kh.KhachHangId
                                   join p in db.Phongs on dp.PhongId equals p.PhongId
                                   join lp in db.LoaiPhongs on p.LoaiPhongId equals lp.LoaiPhongId
                                   join hddp in db.HoaDonDatPhongs on dp.DatPhongId equals hddp.DatPhongId
                                   join hd in db.HoaDons on hddp.HoaDonId equals hd.HoaDonId
                                   join tt in db.ThanhToans on hd.HoaDonId equals tt.HoaDonId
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

                                       PhongId = p.PhongId,
                                       LoaiPhongId = lp.LoaiPhongId,
                                       TenLoaiPhong = lp.TenLoaiPhong,
                                       SoPhong = p.SoPhong,
                                       Tang = p.Tang,
                                       SoLuongNguoi = p.SoLuongNguoi,
                                       GiaPhong = p.GiaPhong,


                                       KhachHangId = kh.KhachHangId,
                                       HoTen = kh.HoTen,
                                       Cccd = kh.Cccd,
                                       NgaySinh = kh.NgaySinh,
                                       GioiTinh = kh.GioiTinh,
                                       SoDienThoai = kh.SoDienThoai,
                                       DiaChi = kh.DiaChi,

                                       HoaDonId = tt.HoaDonId,
                                       PhuongThucThanhToan = tt.PhuongThucThanhToan,
                                       TrangThaiThanhToan = tt.TrangThaiThanhToan,
                                       NgayThanhToan = tt.NgayThanhToan,
                                       SoTienThanhToan = tt.SoTienThanhToan,
                                       TrangThaiHoaDon = hd.TrangThaiHoaDon,
                                       NgayLap = hd.NgayLap,
                                       TongTienHoaDon = hd.TongTienHoaDon

                                   }).FirstOrDefault();

            if (chiTietHoaDon == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin đặt phòng!";
                return RedirectToAction("DonDatPhong", "CuaToi");
            }

            return View(chiTietHoaDon);
        }

        [Authentication]
        [RoleAuthorize("KhachHang")]
        [HttpGet]
        public IActionResult ChiTietHoanTien(int datPhongId)
        {
            int? userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("DangNhap", "Access");

            var khachHang = db.KhachHangs.FirstOrDefault(k => k.UserId == userId);
            if (khachHang == null)
                return NotFound();

            // Lấy yêu cầu hoàn tiền liên quan đến đơn đặt phòng
            var yeuCau = db.YeuCauHoanTiens
                .Include(y => y.ThongTinNganHang)
                .FirstOrDefault(y => y.DatPhongId == datPhongId && y.KhachHangId == khachHang.KhachHangId);

            if (yeuCau == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy yêu cầu hoàn tiền cho đơn này.";
                return RedirectToAction("DonDatPhong");
            }

            var datPhong = db.DatPhongs.FirstOrDefault(dp => dp.DatPhongId == datPhongId);

            var vm = new ChiTietHoanTienViewModel
            {
                DatPhongId = datPhong.DatPhongId,
                NgayDat = datPhong.NgayDat,
                NgayNhan = datPhong.NgayNhan,
                NgayTra = datPhong.NgayTra,
                TrangThaiDatPhong = datPhong.TrangThaiDatPhong,
                TongTienDatPhong = datPhong.TongTienDatPhong,

                LyDoHuy = yeuCau.LyDoHuy,
                SoTienDaThanhToan = yeuCau.SoTienDaThanhToan,
                SoTienDuocHoan = yeuCau.SoTienDuocHoan,
                TrangThaiYeuCau = yeuCau.TrangThaiYeuCau,
                NgayYeuCau = (DateTime)yeuCau.NgayYeuCau,
                NgayDuyet = yeuCau.NgayDuyet,
                AdminDuyetID = yeuCau.AdminDuyetId,

                TenNganHang = yeuCau.ThongTinNganHang.TenNganHang,
                SoTaiKhoan = yeuCau.ThongTinNganHang.SoTaiKhoan,
                TenChuTaiKhoan = yeuCau.ThongTinNganHang.TenChuTaiKhoan
            };

            return View(vm);
        }
    }
}
