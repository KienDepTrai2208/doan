using KHOTEL.Models;
using System.ComponentModel.DataAnnotations;

namespace KHOTEL.ViewModel
{
    public class ChiTietHoanTienViewModel
    {
        public int DatPhongId { get; set; }
        public DateTime NgayDat { get; set; }
        public DateTime NgayNhan { get; set; }
        public DateTime NgayTra { get; set; }
        public string TrangThaiDatPhong { get; set; }
        public decimal TongTienDatPhong { get; set; }

        public string LyDoHuy { get; set; }
        public decimal SoTienDaThanhToan { get; set; }
        public decimal SoTienDuocHoan { get; set; }
        public string TrangThaiYeuCau { get; set; }
        public DateTime NgayYeuCau { get; set; }
        public DateTime? NgayDuyet { get; set; }
        public int? AdminDuyetID { get; set; }

        public string TenNganHang { get; set; }
        public string SoTaiKhoan { get; set; }
        public string TenChuTaiKhoan { get; set; }
    }
}
