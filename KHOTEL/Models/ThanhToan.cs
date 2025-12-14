using System;
using System.Collections.Generic;

namespace KHOTEL.Models;

public partial class ThanhToan
{
    public int ThanhToanId { get; set; }

    public int HoaDonId { get; set; }

    public int KhachHangId { get; set; }

    public string? PhuongThucThanhToan { get; set; }

    public DateTime? NgayThanhToan { get; set; }

    public string? TrangThaiThanhToan { get; set; }

    public decimal SoTienThanhToan { get; set; }

    public virtual HoaDon HoaDon { get; set; } = null!;

    public virtual KhachHang KhachHang { get; set; } = null!;
}
