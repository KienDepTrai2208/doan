using System;
using System.Collections.Generic;

namespace KHOTEL.Models;

public partial class LoaiPhong
{
    public int LoaiPhongId { get; set; }

    public string TenLoaiPhong { get; set; } = null!;

    public virtual ICollection<Phong> Phongs { get; set; } = new List<Phong>();
}
