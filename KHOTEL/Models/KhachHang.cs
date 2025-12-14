using System;
using System.Collections.Generic;

namespace KHOTEL.Models;

public partial class KhachHang
{
    public int KhachHangId { get; set; }

    public int? UserId { get; set; }

    public string HoTen { get; set; } = null!;

    public string Cccd { get; set; } = null!;

    public DateTime NgaySinh { get; set; }

    public string GioiTinh { get; set; } = null!;

    public string SoDienThoai { get; set; } = null!;

    public string DiaChi { get; set; } = null!;

    public virtual ICollection<DanhGium> DanhGia { get; set; } = new List<DanhGium>();

    public virtual ICollection<DatPhong> DatPhongs { get; set; } = new List<DatPhong>();

    public virtual ICollection<HoaDon> HoaDons { get; set; } = new List<HoaDon>();

    public virtual ICollection<ThanhToan> ThanhToans { get; set; } = new List<ThanhToan>();

    public virtual ICollection<ThongTinNganHangHoanTien> ThongTinNganHangHoanTiens { get; set; } = new List<ThongTinNganHangHoanTien>();

    public virtual TaiKhoan? User { get; set; }

    public virtual ICollection<YeuCauHoanTien> YeuCauHoanTiens { get; set; } = new List<YeuCauHoanTien>();
}
