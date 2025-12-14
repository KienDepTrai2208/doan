using System;
using System.Collections.Generic;

namespace KHOTEL.Models;

public partial class ThongTinNganHangHoanTien
{
    public int ThongTinNganHangId { get; set; }

    public int KhachHangId { get; set; }

    public string TenNganHang { get; set; } = null!;

    public string SoTaiKhoan { get; set; } = null!;

    public string TenChuTaiKhoan { get; set; } = null!;

    public DateTime? NgayTao { get; set; }

    public virtual KhachHang KhachHang { get; set; } = null!;

    public virtual ICollection<YeuCauHoanTien> YeuCauHoanTiens { get; set; } = new List<YeuCauHoanTien>();
}
