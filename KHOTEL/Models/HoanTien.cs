using System;
using System.Collections.Generic;

namespace KHOTEL.Models;

public partial class HoanTien
{
    public int HoanTienId { get; set; }

    public int YeuCauHoanTienId { get; set; }

    public DateTime? NgayHoanTien { get; set; }

    public decimal SoTienHoan { get; set; }

    public string? PhuongThucHoan { get; set; }

    public string? TrangThaiHoan { get; set; }

    public string? GhiChu { get; set; }

    public virtual YeuCauHoanTien YeuCauHoanTien { get; set; } = null!;
}
