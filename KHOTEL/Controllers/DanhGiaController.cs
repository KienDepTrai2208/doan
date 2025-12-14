using KHOTEL.Models;
using KHOTEL.Services;
using KHOTEL.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KHOTEL.Controllers
{
    public class DanhGiaController : Controller
    {
        private KhotelContext db;
        public DanhGiaController(KhotelContext context)
        {
            db = context;
        }

        [HttpGet]
        public IActionResult TrangDanhGia()
        {
            var list = db.DanhGia
                .Include(x => x.KhachHang)
                .Include(x => x.DatPhong)
                    .ThenInclude(dp => dp.Phong)
                .Select(x => new DanhGiaViewModel
                {
                    DanhGiaId = x.DanhGiaId,
                    HoTen = x.KhachHang.HoTen,
                    SoPhong = x.DatPhong.Phong.SoPhong,
                    Diem = x.Diem,
                    BinhLuan = x.BinhLuan,
                    NgayDanhGia = (DateTime)x.NgayDanhGia
                }).ToList();

            return View(list);
        }
    }
}
