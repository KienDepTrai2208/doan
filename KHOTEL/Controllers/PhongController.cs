using KHOTEL.Filter;
using KHOTEL.Models;
using KHOTEL.Models.Authenticaton;
using KHOTEL.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace KHOTEL.Controllers
{
    public class PhongController : Controller
    {
        private KhotelContext db;
        public PhongController(KhotelContext context)
        {
            db = context;
        }

        //[Authentication]
        //[RoleAuthorize("KhachHang")]
        [HttpGet]
        public IActionResult DanhSachPhong(LocPhongViewModel locPhong)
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

            

            if (!string.IsNullOrEmpty(locPhong.TuKhoa))
            {
                string tuKhoa = locPhong.TuKhoa.ToLower();
                query = query.Where(p =>
                    (p.SoPhong != null && p.SoPhong.ToLower().Contains(tuKhoa)) ||
                    (p.TenLoaiPhong != null && p.TenLoaiPhong.ToLower().Contains(tuKhoa)) ||
                    (p.MoTaPhong != null && p.MoTaPhong.ToLower().Contains(tuKhoa))
                );
            }

            

            var danhSachPhong = query.ToList();

            foreach (var p in danhSachPhong)
            {
                p.AnhDaiDien = db.AnhPhongs
                    .Where(a => a.PhongId == p.PhongId)
                    .Select(a => a.UrlAnh)
                    .FirstOrDefault();

                p.DanhSachAnh = db.AnhPhongs
                    .Where(a => a.PhongId == p.PhongId)
                    .Select(a => a.UrlAnh)
                    .ToList();
            }

            if (!danhSachPhong.Any())
            {
                ViewBag.ThongBao = "Không có phòng nào thỏa mãn điều kiện lọc.";
            }


            ViewBag.LoaiPhongs = db.LoaiPhongs.ToList();
            ViewBag.Filter = locPhong; 
            return View(danhSachPhong);
        }

        //[Authentication]
        //[RoleAuthorize("KhachHang")]
        [HttpGet]
        public IActionResult ChiTietPhong(int id)
        {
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
                             MoTaPhong = p.MoTaPhong,
                             DienTich = p.DienTich,
                             GiaPhong = p.GiaPhong,
                             SoLuongNguoi = p.SoLuongNguoi,
                             HuongPhong = p.HuongPhong,
                             LoaiGiuong = p.LoaiGiuong,
                             CoSoVatChat = p.CoSoVatChat,
                             TrangThaiPhong = p.TrangThaiPhong,
                             DanhSachAnh = db.AnhPhongs
                                 .Where(a => a.PhongId == p.PhongId)
                                 .Select(a => a.UrlAnh)
                                 .ToList(),
                             AnhDaiDien = db.AnhPhongs
                                 .Where(a => a.PhongId == p.PhongId)
                                 .Select(a => a.UrlAnh)
                                 .FirstOrDefault()
                         }).FirstOrDefault();

            if (phong == null)
            {
                return NotFound();
            }

            return View(phong);
        }
    }
}
