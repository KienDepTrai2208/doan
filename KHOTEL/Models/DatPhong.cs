using System;
using System.Collections.Generic;

namespace KHOTEL.Models;

public partial class DatPhong
{
    public int DatPhongId { get; set; }

    public int KhachHangId { get; set; }

    public int PhongId { get; set; }

    public DateTime NgayDat { get; set; }

    public DateTime NgayNhan { get; set; }

    public DateTime NgayTra { get; set; }

    public string? TrangThaiDatPhong { get; set; }

    public string? TrangThaiThanhToanDatPhong { get; set; }

    public string? TrangThaiHoanTien { get; set; }

    public string? GhiChu { get; set; }

    public decimal TongTienDatPhong { get; set; }

    public virtual DanhGium? DanhGium { get; set; }

    public virtual ICollection<HoaDonDatPhong> HoaDonDatPhongs { get; set; } = new List<HoaDonDatPhong>();

    public virtual KhachHang KhachHang { get; set; } = null!;

    public virtual Phong Phong { get; set; } = null!;

    public virtual ICollection<YeuCauHoanTien> YeuCauHoanTiens { get; set; } = new List<YeuCauHoanTien>();
}
