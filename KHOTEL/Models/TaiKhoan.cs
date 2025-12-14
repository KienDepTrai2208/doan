using System;
using System.Collections.Generic;

namespace KHOTEL.Models;

public partial class TaiKhoan
{
    public int UserId { get; set; }

    public string Email { get; set; } = null!;

    public string MatKhau { get; set; } = null!;

    public string VaiTro { get; set; } = "KhachHang";

    public string? MaXacNhan { get; set; }

    public bool DaXacNhan { get; set; } = false;

    public virtual KhachHang? KhachHang { get; set; }
}
