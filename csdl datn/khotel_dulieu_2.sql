USE Khotel; 

INSERT INTO TaiKhoan (Email, MatKhau, VaiTro, MaXacNhan, DaXacNhan)
VALUES
('lta123@drmail.in', '1', 'KhachHang', NULL, 1),
('tvb123@drmail.in', '1', 'KhachHang', NULL, 1),
('ptc123@drmail.in', '1', 'KhachHang', NULL, 1),
('hvd123@drmail.in', '1', 'KhachHang', NULL, 1),
('adminkhotel@drmail.in', '1', 'Admin', NULL, 1);

INSERT INTO KhachHang (UserID, HoTen, CCCD, NgaySinh, GioiTinh, SoDienThoai, DiaChi)
VALUES
(1, N'Phạm Minh', '012345678904', '1999-12-15', N'Nam', '0934567890', N'Cần Thơ'),
(2, N'Nguyễn Văn Khang', '012345678901', '1998-05-12', N'Nam', '0901234567', N'Hà Nội'),
(3, N'Trần Thị Huyền', '012345678902', '2000-08-21', N'Nữ', '0912345678', N'Hồ Chí Minh'),
(4, N'Lê Văn Tuấn', '012345678903', '1995-03-10', N'Nam', '0923456789', N'Đà Nẵng');


INSERT INTO LoaiPhong (TenLoaiPhong) 
VALUES
(N'Studio'),
(N'Standard'),
(N'Superior'),
(N'Deluxe'),
(N'Family'),
(N'Suite');


INSERT INTO Phong (SoPhong, Tang, LoaiPhongID, DienTich, GiaPhong, SoLuongNguoi, HuongPhong, LoaiGiuong, CoSoVatChat, MoTaPhong, TrangThaiPhong)
VALUES
('201', '2', 1, 25, 150000, 2, N'Hướng Vườn', N'1 Giường Đôi', N'TV, Điều hòa, WiFi miễn phí, Tủ lạnh, Phòng tắm - vòi sen, Máy sấy tóc, Nước nóng, Đồ phòng tắm, Khăn tắm, Đèn bàn, Phòng/tủ quần áo, Dụng cụ pha cafe/trà', N'Phòng Studio Hướng Vườn mang đến không gian mở hiện đại, được thiết kế tinh tế và tiện nghi đầy đủ. Từ cửa sổ hoặc ban công, bạn có thể ngắm nhìn khu vườn xanh mát, tận hưởng bầu không khí trong lành và thư giãn tuyệt đối. Đây là lựa chọn lý tưởng cho những ai tìm kiếm sự cân bằng giữa tiện lợi và gần gũi với thiên nhiên.', 'Trong'),
('202', '2', 2, 30, 180000, 2, N'Hướng Vườn', N'1 Giường Đôi', N'TV, Điều hòa, WiFi miễn phí, Tủ lạnh, Phòng tắm - vòi sen, Máy sấy tóc, Nước nóng, Đồ phòng tắm, Khăn tắm, Đèn bàn, Phòng/tủ quần áo, Dụng cụ pha cafe/trà', N'Phòng Standard Hướng Vườn mang đến không gian nghỉ ngơi thoải mái, thiết kế ấm cúng cùng đầy đủ tiện nghi hiện đại như giường êm ái và bàn làm việc nhỏ. Từ khung cửa sổ, bạn có thể chiêm ngưỡng khu vườn xanh mát, tận hưởng sự thư thái và gần gũi với thiên nhiên. Đây là lựa chọn lý tưởng cho du khách muốn trải nghiệm sự tiện nghi, thoải mái với chi phí hợp lý.', 'Trong'),
('203', '2', 3, 35, 200000, 3, N'Hướng Thành Phố', N'1 Giường Queen', N'TV, Điều hòa, WiFi miễn phí, Tủ lạnh, Phòng tắm - vòi sen, Máy sấy tóc, Nước nóng, Đồ phòng tắm, Khăn tắm, Đèn bàn, Phòng/tủ quần áo, Dụng cụ pha cafe/trà', N'Phòng Superior Hướng Thành Phố mang đến không gian nghỉ ngơi rộng rãi, được trang bị đầy đủ tiện nghi hiện đại để đảm bảo sự thoải mái tối đa. Với tầm nhìn hướng ra thành phố sôi động, du khách có thể vừa thư giãn trong không gian riêng tư, vừa cảm nhận trọn vẹn nhịp sống năng động bên ngoài, tạo nên trải nghiệm lưu trú tiện nghi và thú vị.', 'Trong'),
('204', '2', 4, 35, 220000, 3, N'Hướng Biển', N'1 Giường Queen', N'TV, Điều hòa, WiFi miễn phí, Tủ lạnh, Bồn tắm và vòi sen riêng biệt, Máy sấy tóc, Nước nóng, Đồ phòng tắm, Khăn tắm, Đèn bàn, Phòng/tủ quần áo, Dụng cụ pha cafe/trà, Quầy bar mini', N'Phòng Deluxe Hướng Biển mang đến trải nghiệm nghỉ dưỡng sang trọng với không gian rộng rãi, nội thất tinh tế và tiện nghi cao cấp. Từ ban công hoặc cửa sổ lớn, du khách có thể chiêm ngưỡng toàn cảnh biển xanh trong lành, lắng nghe tiếng sóng vỗ và tận hưởng bầu không khí thư giãn tuyệt đối. Đây là lựa chọn hoàn hảo cho những ai mong muốn một kỳ nghỉ đẳng cấp, gắn liền với vẻ đẹp thiên nhiên biển cả.', 'Trong'),
('205', '2', 5, 40, 250000, 5, N'Hướng Thành Phố', N'2 Giường Đôi', N'TV, Điều hòa, WiFi miễn phí, Tủ lạnh, Phòng tắm - vòi sen, Máy sấy tóc, Nước nóng, Đồ phòng tắm, Khăn tắm, Đèn bàn, Phòng/tủ quần áo, Dụng cụ pha cafe/trà', N'Phòng Family Hướng Thành Phố được thiết kế rộng rãi với nhiều giường ngủ, phù hợp cho cả gia đình cùng tận hưởng kỳ nghỉ thoải mái. Trang bị đầy đủ tiện nghi hiện đại và tầm nhìn hướng ra thành phố nhộn nhịp, căn phòng mang đến sự tiện lợi và không gian ấm cúng để gắn kết các thành viên trong suốt chuyến đi.', 'Trong'),
('206', '2', 6, 45, 280000, 4, N'Hướng Biển', N'1 Giường King', N'TV, Điều hòa, WiFi miễn phí, Tủ lạnh, Bồn tắm và vòi sen riêng biệt, Máy sấy tóc, Nước nóng, Đồ phòng tắm, Khăn tắm, Đèn bàn, Phòng/tủ quần áo, Dụng cụ pha cafe/trà, Quầy bar mini', N'Phòng Suite Hướng Biển mang đến không gian sang trọng và đẳng cấp với diện tích rộng rãi, thiết kế tinh tế cùng tiện nghi cao cấp. Từ ban công riêng, du khách có thể chiêm ngưỡng toàn cảnh biển xanh biếc, tận hưởng bầu không khí trong lành và những khoảnh khắc thư giãn tuyệt đối. Đây là lựa chọn lý tưởng cho kỳ nghỉ lãng mạn hoặc trải nghiệm nghỉ dưỡng cao cấp bên bờ biển.', 'Trong'),
('301', '3', 1, 25, 170000, 2, N'Hướng Vườn', N'1 Giường Đôi', N'TV, Điều hòa, WiFi miễn phí, Tủ lạnh, Phòng tắm - vòi sen, Máy sấy tóc, Nước nóng, Đồ phòng tắm, Khăn tắm, Đèn bàn, Phòng/tủ quần áo, Dụng cụ pha cafe/trà', N'Phòng Studio Hướng Vườn mang đến không gian mở hiện đại, được thiết kế tinh tế và tiện nghi đầy đủ. Từ cửa sổ hoặc ban công, bạn có thể ngắm nhìn khu vườn xanh mát, tận hưởng bầu không khí trong lành và thư giãn tuyệt đối. Đây là lựa chọn lý tưởng cho những ai tìm kiếm sự cân bằng giữa tiện lợi và gần gũi với thiên nhiên.', 'Trong'),
('302', '3', 2, 30, 190000, 2, N'Hướng Vườn', N'1 Giường Đôi', N'TV, Điều hòa, WiFi miễn phí, Tủ lạnh, Phòng tắm - vòi sen, Máy sấy tóc, Nước nóng, Đồ phòng tắm, Khăn tắm, Đèn bàn, Phòng/tủ quần áo, Dụng cụ pha cafe/trà', N'Phòng Standard Hướng Vườn mang đến không gian nghỉ ngơi thoải mái, thiết kế ấm cúng cùng đầy đủ tiện nghi hiện đại như giường êm ái và bàn làm việc nhỏ. Từ khung cửa sổ, bạn có thể chiêm ngưỡng khu vườn xanh mát, tận hưởng sự thư thái và gần gũi với thiên nhiên. Đây là lựa chọn lý tưởng cho du khách muốn trải nghiệm sự tiện nghi, thoải mái với chi phí hợp lý.', 'Trong'),
('303', '3', 3, 35, 210000, 3, N'Hướng Thành Phố', N'1 Giường Queen', N'TV, Điều hòa, WiFi miễn phí, Tủ lạnh, Phòng tắm - vòi sen, Máy sấy tóc, Nước nóng, Đồ phòng tắm, Khăn tắm, Đèn bàn, Phòng/tủ quần áo, Dụng cụ pha cafe/trà', N'Phòng Superior Hướng Thành Phố mang đến không gian nghỉ ngơi rộng rãi, được trang bị đầy đủ tiện nghi hiện đại để đảm bảo sự thoải mái tối đa. Với tầm nhìn hướng ra thành phố sôi động, du khách có thể vừa thư giãn trong không gian riêng tư, vừa cảm nhận trọn vẹn nhịp sống năng động bên ngoài, tạo nên trải nghiệm lưu trú tiện nghi và thú vị.', 'Trong'),
('304', '3', 4, 35, 240000, 3, N'Hướng Biển', N'1 Giường Queen', N'TV, Điều hòa, WiFi miễn phí, Tủ lạnh, Bồn tắm và vòi sen riêng biệt, Máy sấy tóc, Nước nóng, Đồ phòng tắm, Khăn tắm, Đèn bàn, Phòng/tủ quần áo, Dụng cụ pha cafe/trà, Quầy bar mini', N'Phòng Deluxe Hướng Biển mang đến trải nghiệm nghỉ dưỡng sang trọng với không gian rộng rãi, nội thất tinh tế và tiện nghi cao cấp. Từ ban công hoặc cửa sổ lớn, du khách có thể chiêm ngưỡng toàn cảnh biển xanh trong lành, lắng nghe tiếng sóng vỗ và tận hưởng bầu không khí thư giãn tuyệt đối. Đây là lựa chọn hoàn hảo cho những ai mong muốn một kỳ nghỉ đẳng cấp, gắn liền với vẻ đẹp thiên nhiên biển cả.', 'Trong'),
('305', '3', 5, 40, 270000, 5, N'Hướng Thành Phố', N'2 Giường Đôi', N'TV, Điều hòa, WiFi miễn phí, Tủ lạnh, Phòng tắm - vòi sen, Máy sấy tóc, Nước nóng, Đồ phòng tắm, Khăn tắm, Đèn bàn, Phòng/tủ quần áo, Dụng cụ pha cafe/trà', N'Phòng Family Hướng Thành Phố được thiết kế rộng rãi với nhiều giường ngủ, phù hợp cho cả gia đình cùng tận hưởng kỳ nghỉ thoải mái. Trang bị đầy đủ tiện nghi hiện đại và tầm nhìn hướng ra thành phố nhộn nhịp, căn phòng mang đến sự tiện lợi và không gian ấm cúng để gắn kết các thành viên trong suốt chuyến đi.', 'Trong'),
('306', '3', 6, 45, 290000, 4, N'Hướng Biển', N'1 Giường King', N'TV, Điều hòa, WiFi miễn phí, Tủ lạnh, Bồn tắm và vòi sen riêng biệt, Máy sấy tóc, Nước nóng, Đồ phòng tắm, Khăn tắm, Đèn bàn, Phòng/tủ quần áo, Dụng cụ pha cafe/trà, Quầy bar mini', N'Phòng Suite Hướng Biển mang đến không gian sang trọng và đẳng cấp với diện tích rộng rãi, thiết kế tinh tế cùng tiện nghi cao cấp. Từ ban công riêng, du khách có thể chiêm ngưỡng toàn cảnh biển xanh biếc, tận hưởng bầu không khí trong lành và những khoảnh khắc thư giãn tuyệt đối. Đây là lựa chọn lý tưởng cho kỳ nghỉ lãng mạn hoặc trải nghiệm nghỉ dưỡng cao cấp bên bờ biển.', 'Trong');

INSERT INTO DichVu (TenDichVu, GiaDichVu, MoTaDichVu)
VALUES
(N'Ăn sáng', 50000, N'Dịch vụ ăn sáng'),
(N'Giặt ủi', 50000, N'Dịch vụ giặt ủi quần áo'),
(N'Spa', 300000, N'Dịch vụ spa làm Đẹp'),
(N'Dịch vụ đưa đón', 150000, N'Dịch vụ đưa đón'),
(N'Thuê xe máy', 70000, N'Dịch vụ thuê xe máy di chuyển tự do');

INSERT INTO DatPhong
(KhachHangID, PhongID, NgayDat, NgayNhan, NgayTra,
 TrangThaiDatPhong, TrangThaiThanhToanDatPhong, GhiChu, TongTienDatPhong)
VALUES
(1, 1, '2025-09-01', '2025-09-03', '2025-09-05', 'HoanThanh', 'DaThanhToan', N'Tốt', 300000),
(2, 2, '2025-09-02', '2025-09-04', '2025-09-06', 'HoanThanh', 'DaThanhToan', N'Hài lòng', 360000),
(3, 3, '2025-09-03', '2025-09-05', '2025-09-08', 'HoanThanh', 'DaThanhToan', N'Rộng rãi', 600000),
(4, 4, '2025-09-04', '2025-09-06', '2025-09-09', 'HoanThanh', 'DaThanhToan', N'View đẹp', 660000),
(1, 5, '2025-10-01', '2025-10-03', '2025-10-05', 'HoanThanh', 'DaThanhToan', N'Hài lòng', 500000),
(2, 6, '2025-10-02', '2025-10-04', '2025-10-06', 'HoanThanh', 'DaThanhToan', N'Hài lòng', 560000),
(3, 7, '2025-10-03', '2025-10-05', '2025-10-07', 'HoanThanh', 'DaThanhToan', N'Hài lòng', 340000),
(4, 8, '2025-10-04', '2025-10-06', '2025-10-08', 'HoanThanh', 'DaThanhToan', N'Hài lòng', 380000),
(1, 9,  '2025-11-01', '2025-11-03', '2025-11-05', 'HoanThanh', 'DaThanhToan', N'Tốt', 420000),
(2,10,  '2025-11-02', '2025-11-04', '2025-11-07', 'HoanThanh', 'DaThanhToan', N'Rộng rãi', 720000),
(3,11,  '2025-11-03', '2025-11-05', '2025-11-07', 'HoanThanh', 'DaThanhToan', N'View đẹp', 400000),
(4,12,  '2025-11-04', '2025-11-06', '2025-11-09', 'HoanThanh', 'DaThanhToan', N'View đẹp', 660000),
(1, 1, '2025-12-01', '2025-12-03', '2025-12-05', 'HoanThanh', 'DaThanhToan', N'Rộng rãi', 300000),
(2, 2, '2025-12-02', '2025-12-04', '2025-12-06', 'HoanThanh', 'DaThanhToan', N'View đẹp', 360000),
(3, 3, '2025-12-03', '2025-12-05', '2025-12-07', 'HoanThanh', 'DaThanhToan', N'Rộng rãi', 400000),
(4, 4, '2025-12-04', '2025-12-06', '2025-12-09', 'HoanThanh', 'DaThanhToan', N'Tốt', 660000),
(1, 5, '2025-12-05', '2025-12-07', '2025-12-09', 'HoanThanh', 'DaThanhToan', N'Tốt', 500000),
(2, 6, '2025-12-06', '2025-12-08', '2025-12-10', 'HoanThanh', 'DaThanhToan', N'View đẹp', 560000),
(3, 7, '2025-12-07', '2025-12-09', '2025-12-11', 'HoanThanh', 'DaThanhToan', N'Tốt', 340000),
(4, 8, '2025-12-08', '2025-12-10', '2025-12-12', 'HoanThanh', 'DaThanhToan', N'View đẹp', 380000);



INSERT INTO HoaDon (KhachHangID, NgayLap, TongTienHoaDon, TrangThaiHoaDon)
SELECT
    KhachHangID,
    NgayDat,
    TongTienDatPhong,
    N'DaThanhToan'
FROM DatPhong
ORDER BY DatPhongID;


WITH HD AS (
    SELECT HoaDonID,
           ROW_NUMBER() OVER (ORDER BY HoaDonID) AS rn
    FROM HoaDon
),
DP AS (
    SELECT DatPhongID,
           ROW_NUMBER() OVER (ORDER BY DatPhongID) AS rn
    FROM DatPhong
)
INSERT INTO HoaDon_DatPhong (HoaDonID, DatPhongID)
SELECT h.HoaDonID, d.DatPhongID
FROM HD h
JOIN DP d ON h.rn = d.rn;

INSERT INTO ThanhToan
(HoaDonID, KhachHangID, PhuongThucThanhToan, NgayThanhToan, TrangThaiThanhToan, SoTienThanhToan)
SELECT
    h.HoaDonID,
    d.KhachHangID,
    N'TienMat',
    d.NgayDat,
    N'ThanhCong',
    d.TongTienDatPhong
FROM HoaDon h
JOIN HoaDon_DatPhong hd_dp ON h.HoaDonID = hd_dp.HoaDonID
JOIN DatPhong d ON hd_dp.DatPhongID = d.DatPhongID;

INSERT INTO DanhGia (DatPhongID, KhachHangID, Diem, BinhLuan, NgayDanhGia)
SELECT
    DatPhongID,
    KhachHangID,
    5,
    N'Dịch vụ rất tốt',
    DATEADD(DAY, 1, NgayTra)
FROM DatPhong;




DELETE FROM HoaDon_DatPhong;
DELETE FROM ThanhToan;
DELETE FROM DanhGia;
DELETE FROM DatPhong;
DELETE FROM HoaDon;

DELETE FROM DichVu;
DELETE FROM AnhPhong;

DELETE FROM Phong;
DELETE FROM LoaiPhong;
DELETE FROM KhachHang;
DELETE FROM TaiKhoan;



DBCC CHECKIDENT ('HoaDon_DatPhong', RESEED, 0);
DBCC CHECKIDENT ('ThanhToan', RESEED, 0);
DBCC CHECKIDENT ('DanhGia', RESEED, 0);
DBCC CHECKIDENT ('DatPhong', RESEED, 0);
DBCC CHECKIDENT ('HoaDon', RESEED, 0);


DBCC CHECKIDENT ('DichVu', RESEED, 0);
DBCC CHECKIDENT ('AnhPhong', RESEED, 0);
DBCC CHECKIDENT ('Phong', RESEED, 0);
DBCC CHECKIDENT ('LoaiPhong', RESEED, 0);
DBCC CHECKIDENT ('KhachHang', RESEED, 0);
DBCC CHECKIDENT ('TaiKhoan', RESEED, 0);