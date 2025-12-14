using KHOTEL.Models;
using System.ComponentModel.DataAnnotations;

namespace KHOTEL.ViewModel
{
    public class DatPhongViewModel
    {
        public int DatPhongId { get; set; }
        public DateTime NgayDat { get; set; }
        public DateTime NgayNhan { get; set; }
        public DateTime NgayTra { get; set; }
        public string? TrangThaiDatPhong { get; set; }
        public string? TrangThaiThanhToanDatPhong { get; set; }
        public string? GhiChu { get; set; }
        public decimal TongTienDatPhong { get; set; }



        public int PhongId { get; set; }
        public int LoaiPhongId { get; set; }
        public string? TenLoaiPhong { get; set; }
        public string SoPhong { get; set; } = null!;
        public string Tang { get; set; } = null!;
        public int SoLuongNguoi { get; set; }
        public decimal GiaPhong { get; set; }


        public int UserId { get; set; }
        public int KhachHangId { get; set; }
        public string HoTen { get; set; } = null!;
        public string Cccd { get; set; } = null!;
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; } = null!;
        public string SoDienThoai { get; set; } = null!;
        public string DiaChi { get; set; } = null!;

        public bool DaDanhGia { get; set; } = false;


        public int ThanhToanId { get; set; }
        public int HoaDonId { get; set; }
        public string? PhuongThucThanhToan { get; set; }
        public DateTime? NgayThanhToan { get; set; }
        public string? TrangThaiThanhToan { get; set; }
        public decimal SoTienThanhToan { get; set; }
        public string? TrangThaiHoaDon { get; set; }

        public decimal? TongTienHoaDon { get; set; }
        public DateTime? NgayLap { get; set; }

        public string? TrangThaiHoanTien { get; set; }

    }

}
