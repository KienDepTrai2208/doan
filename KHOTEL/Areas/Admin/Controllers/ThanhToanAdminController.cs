using KHOTEL.Filter;
using KHOTEL.Models;
using KHOTEL.Models.Authenticaton;
using KHOTEL.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace KHOTEL.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ThanhToanAdminController : Controller
    {
        private readonly KhotelContext db;

        public ThanhToanAdminController(KhotelContext context)
        {
            db = context;
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpGet]
        public IActionResult ThanhToanAdmin(int id)
        {
            var datPhong = (from dp in db.DatPhongs
                           join kh in db.KhachHangs on dp.KhachHangId equals kh.KhachHangId
                           join p in db.Phongs on dp.PhongId equals p.PhongId
                           join lp in db.LoaiPhongs on p.LoaiPhongId equals lp.LoaiPhongId
                           where dp.DatPhongId == id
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
                               DiaChi = kh.DiaChi

                           }).FirstOrDefault();

            if (datPhong == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy đơn đặt phòng!";
                return RedirectToAction("QLDatPhong", "DatPhongAdmin");
            }

            return View(datPhong);
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        [HttpPost]
        public IActionResult XacNhanThanhToan(int datPhongId, string phuongThuc)
        {
            var dp = db.DatPhongs.FirstOrDefault(x => x.DatPhongId == datPhongId);

            if (dp == null)
                return NotFound();

            
            if (dp.TrangThaiThanhToanDatPhong == "DaThanhToan")
            {
                TempData["ErrorMessage"] = "Đơn phòng này đã thanh toán trước đó!";
                return RedirectToAction("QLDatPhong", "DatPhongAdmin");
            }

            var hoaDon = new HoaDon
            {
                KhachHangId = dp.KhachHangId,
                NgayLap = DateTime.Now,
                TongTienHoaDon = dp.TongTienDatPhong,
                TrangThaiHoaDon = "DaThanhToan"
            };

            db.HoaDons.Add(hoaDon);
            db.SaveChanges();

            
            var hddp = new HoaDonDatPhong
            {
                HoaDonId = hoaDon.HoaDonId,
                DatPhongId = dp.DatPhongId
            };

            db.HoaDonDatPhongs.Add(hddp);

            
            var thanhToan = new ThanhToan
            {
                HoaDonId = hoaDon.HoaDonId,
                KhachHangId = dp.KhachHangId,
                PhuongThucThanhToan = phuongThuc,
                NgayThanhToan = DateTime.Now,
                TrangThaiThanhToan = "ThanhCong",
                SoTienThanhToan = dp.TongTienDatPhong
            };

            db.ThanhToans.Add(thanhToan);

            
            dp.TrangThaiThanhToanDatPhong = "DaThanhToan";
            //dp.TrangThaiDatPhong = "HoanThanh";

            db.SaveChanges();

            TempData["Success"] = "Thanh toán thành công!";
            return RedirectToAction("QLDatPhong", "DatPhongAdmin");
        }
    }
}

