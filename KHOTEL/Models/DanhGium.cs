using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System;
using System.Collections.Generic;

namespace KHOTEL.Models;

public partial class DanhGium
{
    public int DanhGiaId { get; set; }

    public int DatPhongId { get; set; }

    public int KhachHangId { get; set; }

    public int Diem { get; set; }

    public string? BinhLuan { get; set; }

    public DateTime? NgayDanhGia { get; set; }

    [ValidateNever]
    public virtual DatPhong DatPhong { get; set; } = null!;
    [ValidateNever]
    public virtual KhachHang KhachHang { get; set; } = null!;
}
