using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using KHOTEL.ViewModel;

namespace KHOTEL.Services
{
    public class HoaDonPdfService
    {
        public byte[] GeneratePdf(DatPhongViewModel model)
        {
            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Size(PageSizes.A4);
                    page.PageColor(Colors.White);

                    page.Header().Column(col =>
                    {
                        col.Item().Text("KHÁCH SẠN KHOTEL")
                            .Bold()
                            .FontSize(24)
                            .AlignCenter()
                            .FontColor(Colors.Blue.Darken2);

                        col.Item().Text("Địa chỉ: 1450 Nguyễn Tất Thành, Thanh Khê Đông, Thanh Khê, Đà Nẵng, Việt Nam")
                            .AlignCenter().FontSize(11);

                        col.Item().Text("Số điện thoại: +84 869 55 0706")
                            .AlignCenter().FontSize(11);

                        col.Item().Text("Email: KHotel@gmail.com")
                            .AlignCenter().FontSize(11);

                        col.Item().PaddingVertical(10);

                        col.Item().Text($"HÓA ĐƠN THANH TOÁN #{model.HoaDonId}")
                            .Bold()
                            .FontSize(18)
                            .AlignCenter()
                            .FontColor(Colors.Black);
                    });

                    page.Content().Column(col =>
                    {
                        col.Item().PaddingVertical(5);

                        col.Item().Text("THÔNG TIN KHÁCH HÀNG").Bold().FontSize(14);
                        col.Item().Text($"Họ tên: {model.HoTen}");
                        col.Item().Text($"CCCD: {model.Cccd}");
                        col.Item().Text($"Giới tính: {model.GioiTinh}");
                        col.Item().Text($"Số điện thoại: {model.SoDienThoai}");
                        col.Item().Text($"Địa chỉ: {model.DiaChi}");
                        col.Item().PaddingVertical(10);

                        col.Item().Text("THÔNG TIN PHÒNG").Bold().FontSize(14);
                        col.Item().Text($"Số phòng: {model.SoPhong}");
                        col.Item().Text($"Tầng: {model.Tang}");
                        col.Item().Text($"Loại phòng: {model.TenLoaiPhong}");
                        col.Item().Text($"Giá phòng: {model.GiaPhong:N0} VND");
                        col.Item().Text($"Ngày nhận phòng: {model.NgayNhan.ToString("dd/MM/yyyy")}");
                        col.Item().Text($"Ngày trả phòng: {model.NgayTra.ToString("dd/MM/yyyy")}");
                        col.Item().PaddingVertical(10);

                        col.Item().Text("THÔNG TIN THANH TOÁN").Bold().FontSize(14);
                        col.Item().Text($"Trạng thái: {model.TrangThaiHoaDon}");
                        col.Item().Text($"Ngày lập: {model.NgayLap?.ToString("dd/MM/yyyy")}");
                        col.Item().Text($"Ngày thanh toán: {model.NgayThanhToan?.ToString("dd/MM/yyyy")}");
                        col.Item().PaddingVertical(10);

                        col.Item().Text($"TỔNG TIỀN: {model.TongTienHoaDon:N0} VND")
                            .FontSize(18).Bold().FontColor(Colors.Red.Medium);
                    });

                    page.Footer().AlignCenter().Text("Cảm ơn quý khách đã sử dụng dịch vụ của KHOTEL!");
                });
            });

            return document.GeneratePdf();
        }

    }
}
