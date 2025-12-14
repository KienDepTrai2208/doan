using System;
using System.Collections.Generic;

namespace KHOTEL.Models;

public partial class Phong
{
    public int PhongId { get; set; }

    public string SoPhong { get; set; } = null!;

    public string Tang { get; set; } = null!;

    public int LoaiPhongId { get; set; }

    public int DienTich { get; set; }

    public decimal GiaPhong { get; set; }

    public int SoLuongNguoi { get; set; }

    public string HuongPhong { get; set; } = null!;

    public string? LoaiGiuong { get; set; }

    public string? CoSoVatChat { get; set; }

    public string? MoTaPhong { get; set; }

    public string? TrangThaiPhong { get; set; }

    public virtual ICollection<AnhPhong> AnhPhongs { get; set; } = new List<AnhPhong>();

    public virtual ICollection<DatPhong> DatPhongs { get; set; } = new List<DatPhong>();

    public virtual LoaiPhong LoaiPhong { get; set; } = null!;
}
