using System;
using System.Collections.Generic;

namespace KHOTEL.Models;

public partial class DichVu
{
    public int DichVuId { get; set; }

    public string TenDichVu { get; set; } = null!;

    public decimal GiaDichVu { get; set; }

    public string? MoTaDichVu { get; set; }

    public string? UrlAnhDichVu { get; set; }
}
