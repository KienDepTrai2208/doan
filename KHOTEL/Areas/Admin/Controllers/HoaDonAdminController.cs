using KHOTEL.Filter;
using KHOTEL.Models;
using KHOTEL.Models.Authenticaton;
using KHOTEL.Services;
using KHOTEL.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace KHOTEL.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HoaDonAdminController : Controller
    {
        private KhotelContext db;
        public HoaDonAdminController(KhotelContext context)
        {
            db = context;
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult QLHoaDon(string? trangThai, string? search, int page = 1, int pageSize = 6)
        {
            var query = from dp in db.DatPhongs
                        join kh in db.KhachHangs on dp.KhachHangId equals kh.KhachHangId
                        join p in db.Phongs on dp.PhongId equals p.PhongId
                        join lp in db.LoaiPhongs on p.LoaiPhongId equals lp.LoaiPhongId
                        join hddp in db.HoaDonDatPhongs on dp.DatPhongId equals hddp.DatPhongId
                        join hd in db.HoaDons on hddp.HoaDonId equals hd.HoaDonId
                        join tt in db.ThanhToans on hd.HoaDonId equals tt.HoaDonId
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
                        };

            // Lọc theo trạng thái hóa đơn
            if (!string.IsNullOrEmpty(trangThai))
            {
                query = query.Where(x => x.TrangThaiHoaDon == trangThai);
            }

            // Tìm kiếm
            if (!string.IsNullOrEmpty(search))
            {
                string keyword = search.Trim().ToLower();

                query = query.Where(x =>
                    x.HoTen.ToLower().Contains(keyword) ||
                    x.SoPhong.ToLower().Contains(keyword) ||
                    x.HoaDonId.ToString().Contains(keyword)
                );
            }

            var totalCount = query.Count();

            var dsHoaDon = query
                .OrderByDescending(x => x.NgayLap)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            if (!dsHoaDon.Any())
            {
                ViewBag.ThongBao = "Không có dữ liệu nào";
            }

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalCount / pageSize);
            ViewBag.TrangThai = trangThai;
            ViewBag.Search = search;

            return View(dsHoaDon);
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult ChiTietHoaDonAdmin(int id, string? returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            var chiTietHoaDon = (from dp in db.DatPhongs
                                 join kh in db.KhachHangs on dp.KhachHangId equals kh.KhachHangId
                                 join p in db.Phongs on dp.PhongId equals p.PhongId
                                 join lp in db.LoaiPhongs on p.LoaiPhongId equals lp.LoaiPhongId
                                 join hddp in db.HoaDonDatPhongs on dp.DatPhongId equals hddp.DatPhongId
                                 join hd in db.HoaDons on hddp.HoaDonId equals hd.HoaDonId
                                 join tt in db.ThanhToans on hd.HoaDonId equals tt.HoaDonId
                                 where hd.HoaDonId == id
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
                TempData["ErrorMessage"] = "Không tìm thấy thông tin!";
                return RedirectToAction("QLHoaDon");
            }

            return View(chiTietHoaDon);
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        public IActionResult ExportPdf(int id)
        {
            var hoaDon = (from dp in db.DatPhongs
                          join kh in db.KhachHangs on dp.KhachHangId equals kh.KhachHangId
                          join p in db.Phongs on dp.PhongId equals p.PhongId
                          join lp in db.LoaiPhongs on p.LoaiPhongId equals lp.LoaiPhongId
                          join hddp in db.HoaDonDatPhongs on dp.DatPhongId equals hddp.DatPhongId
                          join hd in db.HoaDons on hddp.HoaDonId equals hd.HoaDonId
                          join tt in db.ThanhToans on hd.HoaDonId equals tt.HoaDonId
                          where hd.HoaDonId == id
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

            if (hoaDon == null)
                return NotFound();

            var pdfService = new HoaDonPdfService();
            var file = pdfService.GeneratePdf(hoaDon);

            return File(file, "application/pdf", $"HoaDon_{hoaDon.HoaDonId}.pdf");
        }


    }
}
