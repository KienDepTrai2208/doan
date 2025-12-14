using KHOTEL.Models;
using System.ComponentModel.DataAnnotations;

namespace KHOTEL.ViewModel
{
    public class PhongViewModel
    {
        public int PhongId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số phòng")]
        public string SoPhong { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng nhập tầng")]
        public string Tang { get; set; } = null!;

        public string? TrangThaiPhong { get; set; }




        [Required(ErrorMessage = "Vui lòng chọn loại phòng")]
        public int LoaiPhongId { get; set; }

        public string? TenLoaiPhong { get; set; }




        [Required(ErrorMessage = "Vui lòng nhập diện tích")]
        public int DienTich { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập giá")]
        public decimal GiaPhong { get; set; }

        [Required(ErrorMessage = "Vui lòng số lượng người")]
        public int SoLuongNguoi { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn hướng phòng")]
        public string HuongPhong { get; set; } = null!;

        [Required(ErrorMessage = "Vui lòng chọn loại giường")]
        public string? LoaiGiuong { get; set; }

        public List<string>? CoSoVatChatList { get; set; }
        public string? CoSoVatChat { get; set; }

        public string? MoTaPhong { get; set; }

        public List<IFormFile>? AnhPhongs { get; set; } = new List<IFormFile>();
        public List<string>? DanhSachAnh { get; set; } = new List<string>();

        public string? AnhDaiDien { get; set; }

    }
}
