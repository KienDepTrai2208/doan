using KHOTEL.Filter;
using KHOTEL.Models;
using KHOTEL.Models.Authenticaton;
using KHOTEL.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace KHOTEL.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class TrangChuAdminController : Controller
    {
        private readonly KhotelContext _db;

        public TrangChuAdminController(KhotelContext db)
        {
            _db = db;
        }

        [Authentication]
        [RoleAuthorize("Admin")]
        public IActionResult TrangChuAdmin()
        {
            var vm = new AdminDashboardViewModel();

            DateTime today = DateTime.Today;
            DateTime startToday = today;
            DateTime endToday = startToday.AddDays(1);

            DateTime firstDayMonth = new DateTime(today.Year, today.Month, 1);
            DateTime firstDayNextMonth = firstDayMonth.AddMonths(1);

            DateTime firstDayYear = new DateTime(today.Year, 1, 1);
            DateTime firstDayNextYear = firstDayYear.AddYears(1);

            // ================= DOANH THU THỰC TẾ (Đã trừ tiền hoàn) =================
            var hoaDonsHomNay = _db.HoaDons.AsNoTracking()
                .Where(x => x.NgayLap >= startToday && x.NgayLap < endToday && x.TrangThaiHoaDon == "DaThanhToan");

            var hoaDonsThang = _db.HoaDons.AsNoTracking()
                .Where(x => x.NgayLap >= firstDayMonth && x.NgayLap < firstDayNextMonth && x.TrangThaiHoaDon == "DaThanhToan");

            var hoaDonsNam = _db.HoaDons.AsNoTracking()
                .Where(x => x.NgayLap >= firstDayYear && x.NgayLap < firstDayNextYear && x.TrangThaiHoaDon == "DaThanhToan");

            var tienHoanHomNay = _db.HoanTiens.AsNoTracking()
                .Where(x => x.NgayHoanTien >= startToday && x.NgayHoanTien < endToday && x.TrangThaiHoan == "ThanhCong")
                .Sum(x => (decimal?)x.SoTienHoan) ?? 0;

            var tienHoanThang = _db.HoanTiens.AsNoTracking()
                .Where(x => x.NgayHoanTien >= firstDayMonth && x.NgayHoanTien < firstDayNextMonth && x.TrangThaiHoan == "ThanhCong")
                .Sum(x => (decimal?)x.SoTienHoan) ?? 0;

            var tienHoanNam = _db.HoanTiens.AsNoTracking()
                .Where(x => x.NgayHoanTien >= firstDayYear && x.NgayHoanTien < firstDayNextYear && x.TrangThaiHoan == "ThanhCong")
                .Sum(x => (decimal?)x.SoTienHoan) ?? 0;

            vm.DoanhThuHomNay = (hoaDonsHomNay.Sum(x => (decimal?)x.TongTienHoaDon) ?? 0) - tienHoanHomNay;
            vm.DoanhThuThangNay = (hoaDonsThang.Sum(x => (decimal?)x.TongTienHoaDon) ?? 0) - tienHoanThang;
            vm.DoanhThuNamNay = (hoaDonsNam.Sum(x => (decimal?)x.TongTienHoaDon) ?? 0) - tienHoanNam;

            vm.TienHoanHomNay = tienHoanHomNay;
            vm.TienHoanThangNay = tienHoanThang;
            vm.TienHoanNamNay = tienHoanNam;

            // ================= PHÒNG =================
            vm.TongPhong = _db.Phongs.Count();
            var trangThaiDangDat = new List<string> { "ChoXacNhan", "DaXacNhan", "DaNhanPhong", "DaTraPhong" };
            vm.PhongDaDat = _db.DatPhongs
                .Where(x => trangThaiDangDat.Contains(x.TrangThaiDatPhong))
                .Select(x => x.PhongId)
                .Distinct()
                .Count();
            vm.PhongTrong = vm.TongPhong - vm.PhongDaDat;
            vm.PhongBaoTri = _db.Phongs.Count(x => x.TrangThaiPhong == "BaoTri");

            // ================= LƯỢT ĐẶT / HỦY =================
            vm.LuotDatHomNay = _db.DatPhongs.Count(x => x.NgayDat >= startToday && x.NgayDat < endToday && x.TrangThaiDatPhong != "Huy");
            vm.LuotHuyHomNay = _db.DatPhongs.Count(x => x.NgayDat >= startToday && x.NgayDat < endToday && x.TrangThaiDatPhong == "Huy");

            vm.LuotDatThangNay = _db.DatPhongs.Count(x => x.NgayDat >= firstDayMonth && x.NgayDat < firstDayNextMonth && x.TrangThaiDatPhong != "Huy");
            vm.LuotHuyThangNay = _db.DatPhongs.Count(x => x.NgayDat >= firstDayMonth && x.NgayDat < firstDayNextMonth && x.TrangThaiDatPhong == "Huy");

            // ================= BIỂU ĐỒ =================
            var last30Days = Enumerable.Range(0, 30).Select(i => today.AddDays(-29 + i)).ToList();
            vm.DatPhongTheoNgay_Chart = last30Days.Select(d =>
                _db.DatPhongs.Count(x => x.NgayDat >= d && x.NgayDat < d.AddDays(1) && x.TrangThaiDatPhong != "Huy")
            ).ToList();
            vm.LuotHuyTheoNgay_Chart = last30Days.Select(d =>
                _db.DatPhongs.Count(x => x.NgayDat >= d && x.NgayDat < d.AddDays(1) && x.TrangThaiDatPhong == "Huy")
            ).ToList();

            vm.DoanhThuTheoNgay_Chart = last30Days.Select(d =>
                (_db.HoaDons.Where(x => x.NgayLap >= d && x.NgayLap < d.AddDays(1) && x.TrangThaiHoaDon == "DaThanhToan").Sum(x => (decimal?)x.TongTienHoaDon) ?? 0)
                - (_db.HoanTiens.Where(h => h.NgayHoanTien >= d && h.NgayHoanTien < d.AddDays(1) && h.TrangThaiHoan == "ThanhCong").Sum(h => (decimal?)h.SoTienHoan) ?? 0)
            ).ToList();

            vm.TienHoanTheoNgay_Chart = last30Days.Select(d =>
                _db.HoanTiens.Where(h => h.NgayHoanTien >= d && h.NgayHoanTien < d.AddDays(1) && h.TrangThaiHoan == "ThanhCong").Sum(h => (decimal?)h.SoTienHoan) ?? 0
            ).ToList();

            // Tháng 12 tháng gần nhất
            var last12Months = Enumerable.Range(0, 12).Select(i => new DateTime(today.Year, today.Month, 1).AddMonths(-11 + i)).ToList();
            vm.DatPhongTheoThang_Chart = last12Months.Select(m =>
                _db.DatPhongs.Count(x => x.NgayDat >= m && x.NgayDat < m.AddMonths(1) && x.TrangThaiDatPhong != "Huy")
            ).ToList();
            vm.LuotHuyTheoThang_Chart = last12Months.Select(m =>
                _db.DatPhongs.Count(x => x.NgayDat >= m && x.NgayDat < m.AddMonths(1) && x.TrangThaiDatPhong == "Huy")
            ).ToList();

            vm.DoanhThuTheoThang_Chart = last12Months.Select(m =>
                (_db.HoaDons.Where(x => x.NgayLap >= m && x.NgayLap < m.AddMonths(1) && x.TrangThaiHoaDon == "DaThanhToan").Sum(x => (decimal?)x.TongTienHoaDon) ?? 0)
                - (_db.HoanTiens.Where(h => h.NgayHoanTien >= m && h.NgayHoanTien < m.AddMonths(1) && h.TrangThaiHoan == "ThanhCong").Sum(h => (decimal?)h.SoTienHoan) ?? 0)
            ).ToList();

            vm.TienHoanTheoThang_Chart = last12Months.Select(m =>
                _db.HoanTiens.Where(h => h.NgayHoanTien >= m && h.NgayHoanTien < m.AddMonths(1) && h.TrangThaiHoan == "ThanhCong").Sum(h => (decimal?)h.SoTienHoan) ?? 0
            ).ToList();

            // Năm 5 năm gần nhất (dùng khoảng thời gian, không dùng Year)
            var last5Years = Enumerable.Range(0, 5).Select(i => today.Year - 4 + i).ToList();
            vm.DatPhongTheoNam_Chart = last5Years.Select(y =>
            {
                DateTime startYear = new DateTime(y, 1, 1);
                DateTime endYear = startYear.AddYears(1);
                return _db.DatPhongs.Count(x => x.NgayDat >= startYear && x.NgayDat < endYear && x.TrangThaiDatPhong != "Huy");
            }).ToList();

            vm.LuotHuyTheoNam_Chart = last5Years.Select(y =>
            {
                DateTime startYear = new DateTime(y, 1, 1);
                DateTime endYear = startYear.AddYears(1);
                return _db.DatPhongs.Count(x => x.NgayDat >= startYear && x.NgayDat < endYear && x.TrangThaiDatPhong == "Huy");
            }).ToList();

            vm.DoanhThuTheoNam_Chart = last5Years.Select(y =>
            {
                DateTime startYear = new DateTime(y, 1, 1);
                DateTime endYear = startYear.AddYears(1);
                var hd = _db.HoaDons.Where(x => x.NgayLap >= startYear && x.NgayLap < endYear && x.TrangThaiHoaDon == "DaThanhToan").Sum(x => (decimal?)x.TongTienHoaDon) ?? 0;
                var ht = _db.HoanTiens.Where(h => h.NgayHoanTien >= startYear && h.NgayHoanTien < endYear && h.TrangThaiHoan == "ThanhCong").Sum(h => (decimal?)h.SoTienHoan) ?? 0;
                return hd - ht;
            }).ToList();

            vm.TienHoanTheoNam_Chart = last5Years.Select(y =>
            {
                DateTime startYear = new DateTime(y, 1, 1);
                DateTime endYear = startYear.AddYears(1);
                return _db.HoanTiens.Where(h => h.NgayHoanTien >= startYear && h.NgayHoanTien < endYear && h.TrangThaiHoan == "ThanhCong").Sum(h => (decimal?)h.SoTienHoan) ?? 0;
            }).ToList();

            return View(vm);
        }
    }
}
