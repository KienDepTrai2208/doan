using KHOTEL.Filter;
using KHOTEL.Models;
using KHOTEL.Models.Authenticaton;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KHOTEL.Controllers
{
    public class ThanhToanController : Controller
    {
        private readonly KhotelContext db;

        public ThanhToanController(KhotelContext context)
        {
            db = context;
        }
        [Authentication]
        [RoleAuthorize("KhachHang")]
        public IActionResult ThanhToan(int datPhongId)
        {
            var hoaDon = (from hd in db.HoaDons
                          join hddp in db.HoaDonDatPhongs on hd.HoaDonId equals hddp.HoaDonId
                          where hddp.DatPhongId == datPhongId
                          select hd).FirstOrDefault();

            if (hoaDon == null)
                return NotFound();

            ViewBag.DatPhongId = datPhongId;

            return View(hoaDon);
        }


        [HttpPost]
        [Authentication]
        [RoleAuthorize("KhachHang")]
        public IActionResult ThanhToan(int hoaDonId, string phuongThuc)
        {
            int userId = Convert.ToInt32(HttpContext.Session.GetInt32("UserId"));
            var kh = db.KhachHangs.FirstOrDefault(x => x.UserId == userId);
            var hoaDon = db.HoaDons.FirstOrDefault(x => x.HoaDonId == hoaDonId);
            if (hoaDon == null) return NotFound();

            using (var transaction = db.Database.BeginTransaction())
            {
                try
                {

                    var hdDp = db.HoaDonDatPhongs.FirstOrDefault(x => x.HoaDonId == hoaDonId);
                    var datPhong = db.DatPhongs.FirstOrDefault(d => d.DatPhongId == hdDp.DatPhongId);

                    var thanhToan = new ThanhToan
                    {
                        HoaDonId = hoaDon.HoaDonId,
                        KhachHangId = hoaDon.KhachHangId,
                        PhuongThucThanhToan = phuongThuc,
                        SoTienThanhToan = (decimal)hoaDon.TongTienHoaDon,
                        TrangThaiThanhToan = "ThanhCong",
                        NgayThanhToan = DateTime.Now
                    };

                    db.ThanhToans.Add(thanhToan);

                    hoaDon.TrangThaiHoaDon = "DaThanhToan";

                    if (datPhong != null)
                    {
                        datPhong.TrangThaiDatPhong = "DaXacNhan";
                        datPhong.TrangThaiThanhToanDatPhong = "DaThanhToan";
                    }

                    db.SaveChanges();

                    transaction.Commit();
                    TempData["ThongBao"] = "Thanh toán thành công!";
                    return RedirectToAction("DonDatPhong", "CuaToi");

                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    TempData["ErrorMessage"] = "Thanh toán không thành công. Vui lòng thử lại.";
                    return RedirectToAction("ThanhToan", new
                    {
                        datPhongId = db.HoaDonDatPhongs
                        .Where(h => h.HoaDonId == hoaDonId)
                        .Select(h => h.DatPhongId)
                        .FirstOrDefault()
                    });
                }
            }
        }


        [Authentication]
        [RoleAuthorize("KhachHang")]
        public IActionResult HuyDatPhong(int datPhongId)
        {
            using var transaction = db.Database.BeginTransaction();

            try
            {
                var datPhong = db.DatPhongs.FirstOrDefault(x => x.DatPhongId == datPhongId);
                if (datPhong == null)
                    return NotFound();

                var hoaDonDp = db.HoaDonDatPhongs.FirstOrDefault(h => h.DatPhongId == datPhongId);

                if (hoaDonDp != null)
                {
                    var hoaDonId = hoaDonDp.HoaDonId;


                    var thanhToan = db.ThanhToans.Where(t => t.HoaDonId == hoaDonId).ToList();
                    if (thanhToan.Any())
                        db.ThanhToans.RemoveRange(thanhToan);


                    db.HoaDonDatPhongs.Remove(hoaDonDp);


                    var hoaDon = db.HoaDons.FirstOrDefault(h => h.HoaDonId == hoaDonId);
                    if (hoaDon != null)
                        db.HoaDons.Remove(hoaDon);
                }

                db.DatPhongs.Remove(datPhong);

                db.SaveChanges();
                transaction.Commit();

                TempData["SuccessMessage"] = "Đã hủy đặt phòng thành công!";
                return RedirectToAction("DanhSachPhong", "Phong");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                TempData["ErrorMessage"] = "Lỗi: " + ex.Message;
                return RedirectToAction("DanhSachPhong", "Phong");
            }
        }
    }
}
