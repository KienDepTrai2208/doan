using KHOTEL.Filter;
using KHOTEL.Models;
using KHOTEL.Models.Authenticaton;
using KHOTEL.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace KHOTEL.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class HoanTienAdminController : Controller
    {
        private readonly KhotelContext _db;

        public HoanTienAdminController(KhotelContext context)
        {
            _db = context;
        }

        [HttpGet]
        [Authentication]
        [RoleAuthorize("Admin")]
        public IActionResult QLYeuCauHoanTien(string? trangThai, int page = 1, int pageSize = 6)
        {
            var query = _db.YeuCauHoanTiens
                .Include(x => x.DatPhong)
                    .ThenInclude(dp => dp.KhachHang)
                .AsQueryable();

            if (!string.IsNullOrEmpty(trangThai))
            {
                query = query.Where(x => x.TrangThaiYeuCau == trangThai);
            }

            int totalItems = query.Count();

            var danhSach = query
                .OrderByDescending(x => x.NgayYeuCau)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TrangThai = trangThai;
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalItems / pageSize);

            return View(danhSach);
        }



        [HttpGet]
        [Authentication]
        [RoleAuthorize("Admin")]
        public IActionResult XetDuyet(int id, string? returnUrl)
        {
            var yeuCau = _db.YeuCauHoanTiens
                .Include(x => x.DatPhong)
                .ThenInclude(dp => dp.KhachHang)
                .Include(x => x.ThongTinNganHang)
                .FirstOrDefault(x => x.YeuCauHoanTienId == id);

            if (yeuCau == null || yeuCau.TrangThaiYeuCau != "ChoDuyet")
            {
                TempData["ErrorMessage"] = "Yêu cầu hoàn tiền không hợp lệ!";
                return RedirectToAction("QLYeuCauHoanTien");
            }

            ViewBag.ReturnUrl = returnUrl;

            return View(yeuCau);
        }


        [HttpPost]
        [Authentication]
        [RoleAuthorize("Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult XetDuyet(int yeuCauHoanTienId, string hanhDong, string? returnUrl)
        {
            var yeuCau = _db.YeuCauHoanTiens
                .Include(x => x.DatPhong)
                .FirstOrDefault(x => x.YeuCauHoanTienId == yeuCauHoanTienId);

            if (yeuCau == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy yêu cầu hoàn tiền!";
                return RedirectToAction("QLYeuCauHoanTien");
            }

            if (hanhDong == "Duyet")
            {
                yeuCau.TrangThaiYeuCau = "DaDuyet";
                yeuCau.NgayDuyet = DateTime.Now;

                yeuCau.DatPhong.TrangThaiHoanTien = "DaDuyet";

                // Tạo bản ghi hoàn tiền
                _db.HoanTiens.Add(new HoanTien
                {
                    YeuCauHoanTienId = yeuCau.YeuCauHoanTienId,
                    SoTienHoan = yeuCau.SoTienDuocHoan,
                    PhuongThucHoan = "ChuyenKhoan",
                    TrangThaiHoan = "DangXuLy"
                });

                TempData["SuccessMessage"] = "Đã duyệt yêu cầu và tạo lệnh hoàn tiền!";
            }
            else
            {
                yeuCau.TrangThaiYeuCau = "TuChoi";
                yeuCau.DatPhong.TrangThaiHoanTien = "TuChoi";
                yeuCau.NgayDuyet = DateTime.Now;

                TempData["ThongBao"] = "Đã từ chối yêu cầu hoàn tiền!";
            }

            _db.SaveChanges();

            return !string.IsNullOrEmpty(returnUrl)
                ? Redirect(returnUrl)
                : RedirectToAction("QLYeuCauHoanTien");
        }

        [HttpGet]
        [Authentication]
        [RoleAuthorize("Admin")]
        public IActionResult ChiTietYeuCau(int id, string? returnUrl)
        {
            var yeuCau = _db.YeuCauHoanTiens
                .Include(x => x.DatPhong)
                .ThenInclude(dp => dp.KhachHang)
                .Include(x => x.ThongTinNganHang)
                .Include(x => x.HoanTiens) 
                .FirstOrDefault(x => x.YeuCauHoanTienId == id);

            if (yeuCau == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy yêu cầu hoàn tiền!";
                return RedirectToAction("QLYeuCauHoanTien");
            }

            ViewBag.ReturnUrl = returnUrl;

            return View(yeuCau);
        }

        [HttpGet]
        [Authentication]
        [RoleAuthorize("Admin")]
        public IActionResult XacNhanHoanTien(int id, string? returnUrl)
        {
            var yeuCau = _db.YeuCauHoanTiens
                .Include(x => x.DatPhong)
                .ThenInclude(dp => dp.KhachHang)
                .Include(x => x.HoanTiens)
                .Include(x => x.ThongTinNganHang)
                .FirstOrDefault(x => x.YeuCauHoanTienId == id);

            if (yeuCau == null || yeuCau.TrangThaiYeuCau != "DaDuyet")
            {
                TempData["ErrorMessage"] = "Yêu cầu hoàn tiền không hợp lệ!";
                return RedirectToAction("QLYeuCauHoanTien");
            }

            ViewBag.PhuongThuc = new List<string> { "ChuyenKhoan", "TienMat" };
            ViewBag.ReturnUrl = returnUrl;

            return View(yeuCau);
        }

        [HttpPost]
        [Authentication]
        [RoleAuthorize("Admin")]
        [ValidateAntiForgeryToken]
        public IActionResult XacNhanHoanTien(int yeuCauHoanTienId, string phuongThuc, string? returnUrl)
        {
            var yeuCau = _db.YeuCauHoanTiens
                .Include(x => x.DatPhong)
                .Include(x => x.HoanTiens)
                .FirstOrDefault(x => x.YeuCauHoanTienId == yeuCauHoanTienId);

            if (yeuCau == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy yêu cầu hoàn tiền!";
                return RedirectToAction("QLYeuCauHoanTien");
            }

            var hoanTien = yeuCau.HoanTiens.FirstOrDefault();
            if (hoanTien == null)
            {
                TempData["ErrorMessage"] = "Không có bản ghi hoàn tiền để xử lý!";
                return RedirectToAction("QLYeuCauHoanTien");
            }

            // Cập nhật trạng thái
            hoanTien.PhuongThucHoan = phuongThuc;
            hoanTien.TrangThaiHoan = "ThanhCong";
            hoanTien.NgayHoanTien = DateTime.Now;

            yeuCau.TrangThaiYeuCau = "HoanThanh";
            yeuCau.DatPhong.TrangThaiHoanTien = "DaHoanTien";

            _db.SaveChanges();

            TempData["SuccessMessage"] = "Hoàn tiền thành công!";
            return !string.IsNullOrEmpty(returnUrl) ? Redirect(returnUrl) : RedirectToAction("QLYeuCauHoanTien");
        }

    }
}



