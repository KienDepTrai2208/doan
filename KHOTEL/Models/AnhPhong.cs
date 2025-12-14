using System;
using System.Collections.Generic;

namespace KHOTEL.Models;

public partial class AnhPhong
{
    public int AnhId { get; set; }

    public int PhongId { get; set; }

    public string UrlAnh { get; set; } = null!;

    public virtual Phong Phong { get; set; } = null!;
}
