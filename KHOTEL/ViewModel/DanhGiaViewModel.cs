using KHOTEL.Models;
using System.ComponentModel.DataAnnotations;

namespace KHOTEL.ViewModel
{
    public class DanhGiaViewModel
    {
        public int DanhGiaId { get; set; }
        public int DatPhongId { get; set; }
        public int KhachHangId { get; set; }
        public string HoTen { get; set; } = null!;
        public string SoPhong { get; set; } = null!;
        public int Diem { get; set; }
        public string? BinhLuan { get; set; }
        public DateTime NgayDanhGia { get; set; }
    }
}
