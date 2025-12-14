using System;
using System.Collections.Generic;

namespace KHOTEL.Models;

public partial class HoaDon
{
    public int HoaDonId { get; set; }

    public int KhachHangId { get; set; }

    public DateTime? NgayLap { get; set; }

    public decimal? TongTienHoaDon { get; set; }

    public string? TrangThaiHoaDon { get; set; }

    public virtual ICollection<HoaDonDatPhong> HoaDonDatPhongs { get; set; } = new List<HoaDonDatPhong>();

    public virtual KhachHang KhachHang { get; set; } = null!;

    public virtual ICollection<ThanhToan> ThanhToans { get; set; } = new List<ThanhToan>();
}
