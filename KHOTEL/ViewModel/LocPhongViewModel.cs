using KHOTEL.Models;
using System.ComponentModel.DataAnnotations;


namespace KHOTEL.ViewModel
{
    public class LocPhongViewModel
    {
        public string? TuKhoa { get; set; }
        public decimal? GiaMin { get; set; }
        public decimal? GiaMax { get; set; }
        public int? SoLuongNguoi { get; set; }
        public string? HuongPhong { get; set; }
        public int? LoaiPhongId { get; set; }
    }
}
