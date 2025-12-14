USE Khotel; 

select * from TaiKhoan
select * from KhachHang
select * from LoaiPhong
select * from Phong

select * from DichVu 
select * from Phong_DichVu
select * from DatPhong_DichVu

select * from HoaDon
select * from DatPhong
select * from HoaDon_DatPhong
select * from ThanhToan
select * from ThongTinNganHangHoanTien
select * from YeuCauHoanTien
select * from HoanTien

select * from DanhGia
select * from AnhPhong


DELETE FROM HoaDon_DatPhong
WHERE DatPhongID IN (4, 5, 6);

DELETE FROM HoaDon
WHERE HoaDonID NOT IN (SELECT HoaDonID FROM HoaDon_DatPhong);

DELETE FROM DatPhong
WHERE DatPhongID IN (4, 5, 6);


UPDATE ThanhToan
SET SoTienThanhToan = 0
WHERE ThanhToanID = 5;


