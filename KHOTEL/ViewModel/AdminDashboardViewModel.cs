using System;
using System.Collections.Generic;
using System.Linq;

namespace KHOTEL.ViewModel
{
    public class AdminDashboardViewModel
    {
        // Doanh thu
        public decimal DoanhThuHomNay { get; set; }
        public decimal DoanhThuThangNay { get; set; }
        public decimal DoanhThuNamNay { get; set; }

        // Tiền hoàn
        public decimal TienHoanHomNay { get; set; }
        public decimal TienHoanThangNay { get; set; }
        public decimal TienHoanNamNay { get; set; }

        // Phòng
        public int TongPhong { get; set; }
        public int PhongTrong { get; set; }
        public int PhongDaDat { get; set; }
        public int PhongBaoTri { get; set; }

        // Lượt đặt/hủy
        public int LuotDatHomNay { get; set; }
        public int LuotHuyHomNay { get; set; }
        public int LuotDatThangNay { get; set; }
        public int LuotHuyThangNay { get; set; }

        // Biểu đồ doanh thu
        public List<decimal> DoanhThuTheoNgay_Chart { get; set; } = new();
        public List<decimal> DoanhThuTheoThang_Chart { get; set; } = new();
        public List<decimal> DoanhThuTheoNam_Chart { get; set; } = new();

        public List<decimal> TienHoanTheoNgay_Chart { get; set; } = new();
        public List<decimal> TienHoanTheoThang_Chart { get; set; } = new();
        public List<decimal> TienHoanTheoNam_Chart { get; set; } = new();

        // Biểu đồ lượt đặt/hủy
        public List<int> DatPhongTheoNgay_Chart { get; set; } = new();
        public List<int> DatPhongTheoThang_Chart { get; set; } = new();
        public List<int> DatPhongTheoNam_Chart { get; set; } = new();

        public List<int> LuotHuyTheoNgay_Chart { get; set; } = new();
        public List<int> LuotHuyTheoThang_Chart { get; set; } = new();
        public List<int> LuotHuyTheoNam_Chart { get; set; } = new();

        // Lượt đặt thực tế
        public List<int> LuotDatThucTe_TheoNgay_Chart => DatPhongTheoNgay_Chart.Zip(LuotHuyTheoNgay_Chart, (dat, huy) => dat - huy).ToList();
        public List<int> LuotDatThucTe_TheoThang_Chart => DatPhongTheoThang_Chart.Zip(LuotHuyTheoThang_Chart, (dat, huy) => dat - huy).ToList();
        public List<int> LuotDatThucTe_TheoNam_Chart => DatPhongTheoNam_Chart.Zip(LuotHuyTheoNam_Chart, (dat, huy) => dat - huy).ToList();
    }
}
