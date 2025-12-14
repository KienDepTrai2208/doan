using System;
using System.Collections.Generic;

namespace KHOTEL.Models;

public partial class YeuCauHoanTien
{
    public int YeuCauHoanTienId { get; set; }

    public int DatPhongId { get; set; }

    public int KhachHangId { get; set; }

    public int ThongTinNganHangId { get; set; }

    public DateTime? NgayYeuCau { get; set; }

    public string? LyDoHuy { get; set; }

    public decimal SoTienDaThanhToan { get; set; }

    public decimal SoTienDuocHoan { get; set; }

    public string? TrangThaiYeuCau { get; set; }

    public DateTime? NgayDuyet { get; set; }

    public int? AdminDuyetId { get; set; }

    public virtual DatPhong DatPhong { get; set; } = null!;

    public virtual ICollection<HoanTien> HoanTiens { get; set; } = new List<HoanTien>();

    public virtual KhachHang KhachHang { get; set; } = null!;

    public virtual ThongTinNganHangHoanTien ThongTinNganHang { get; set; } = null!;
}
