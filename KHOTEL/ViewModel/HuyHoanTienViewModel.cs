using KHOTEL.Models;
using System.ComponentModel.DataAnnotations;

namespace KHOTEL.ViewModel
{
    public class HuyHoanTienViewModel
    {
        public int DatPhongId { get; set; }
        public int KhachHangId { get; set; }

        public decimal SoTienDaThanhToan { get; set; }
        public decimal SoTienDuocHoan { get; set; }

        public string LyDoHuy { get; set; }
        public int PhanTramHoan { get; set; }
        public int SoNgayTruocNhan { get; set; }

        public string TenNganHang { get; set; }
        public string SoTaiKhoan { get; set; }
        public string TenChuTaiKhoan { get; set; }
    }
}
