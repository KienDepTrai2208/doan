using System;
using System.Collections.Generic;

namespace KHOTEL.Models;

public partial class HoaDonDatPhong
{
    public int HoaDonDatPhongId { get; set; }

    public int HoaDonId { get; set; }

    public int DatPhongId { get; set; }

    public virtual DatPhong DatPhong { get; set; } = null!;

    public virtual HoaDon HoaDon { get; set; } = null!;
}
