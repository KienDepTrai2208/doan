CREATE DATABASE Khotel;
GO
USE Khotel;
GO

-- ==============================
-- TÀI KHOẢN
-- ==============================
CREATE TABLE TaiKhoan (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Email NVARCHAR(100) UNIQUE NOT NULL,
    MatKhau NVARCHAR(100) NOT NULL,
    VaiTro NVARCHAR(20)
        CONSTRAINT DF_TaiKhoan_VaiTro DEFAULT 'KhachHang'
        CHECK (VaiTro IN ('Admin', 'KhachHang')) NOT NULL,
    MaXacNhan NVARCHAR(10),
    DaXacNhan BIT DEFAULT 0
);

-- ==============================
-- KHÁCH HÀNG
-- ==============================
CREATE TABLE KhachHang (
    KhachHangID INT PRIMARY KEY IDENTITY(1,1),
    UserID INT UNIQUE NOT NULL FOREIGN KEY REFERENCES TaiKhoan(UserID),
    HoTen NVARCHAR(100) NOT NULL,
    CCCD VARCHAR(12) NOT NULL,
    NgaySinh DATETIME NOT NULL,
    GioiTinh NVARCHAR(10) NOT NULL,
    SoDienThoai VARCHAR(15) NOT NULL,
    DiaChi NVARCHAR(200) NOT NULL
);

-- ==============================
-- LOẠI PHÒNG
-- ==============================
CREATE TABLE LoaiPhong (
    LoaiPhongID INT PRIMARY KEY IDENTITY(1,1),
    TenLoaiPhong NVARCHAR(50) NOT NULL
);

-- ==============================
-- PHÒNG
-- ==============================
CREATE TABLE Phong (
    PhongID INT PRIMARY KEY IDENTITY(1,1),
    SoPhong NVARCHAR(10) NOT NULL,
    Tang NVARCHAR(10) NOT NULL,
    LoaiPhongID INT NOT NULL FOREIGN KEY REFERENCES LoaiPhong(LoaiPhongID),
    DienTich INT NOT NULL,
    GiaPhong DECIMAL(18,2) NOT NULL,
    SoLuongNguoi INT NOT NULL,
    HuongPhong NVARCHAR(100) NOT NULL,
    LoaiGiuong NVARCHAR(100),
    CoSoVatChat NVARCHAR(500),
    MoTaPhong NVARCHAR(500),
    TrangThaiPhong VARCHAR(20)
        CHECK (TrangThaiPhong IN ('Trong', 'DaDat', 'BaoTri'))
        DEFAULT 'Trong'
);

-- ==============================
-- ẢNH PHÒNG
-- ==============================
CREATE TABLE AnhPhong (
    AnhID INT PRIMARY KEY IDENTITY(1,1),
    PhongID INT NOT NULL FOREIGN KEY REFERENCES Phong(PhongID),
    UrlAnh NVARCHAR(200) NOT NULL
);

-- ==============================
-- ĐẶT PHÒNG (CÓ ĐẶT CỌC)
-- ==============================
CREATE TABLE DatPhong (
    DatPhongID INT PRIMARY KEY IDENTITY(1,1),
    KhachHangID INT NOT NULL FOREIGN KEY REFERENCES KhachHang(KhachHangID),
    PhongID INT NOT NULL FOREIGN KEY REFERENCES Phong(PhongID),

    NgayDat DATETIME NOT NULL DEFAULT GETDATE(),
    NgayNhan DATETIME NOT NULL,
    NgayTra DATETIME NOT NULL,

    TongTienDatPhong DECIMAL(18,2) NOT NULL,

    TyLeDatCoc INT DEFAULT 50,
    TienCoc DECIMAL(18,2) NOT NULL,

    SoTienDaThanhToan DECIMAL(18,2) DEFAULT 0,
    SoTienConLai DECIMAL(18,2) NOT NULL,

    TrangThaiDatPhong NVARCHAR(20)
        CHECK (TrangThaiDatPhong IN (
            'ChoXacNhan',
            'DaXacNhan',
            'DaNhanPhong',
            'DaTraPhong',
            'HoanThanh',
            'Huy'
        ))
        DEFAULT 'ChoXacNhan',

    GhiChu NVARCHAR(500)
);

-- ==============================
-- DỊCH VỤ
-- ==============================
CREATE TABLE DichVu (
    DichVuID INT PRIMARY KEY IDENTITY(1,1),
    TenDichVu NVARCHAR(100) NOT NULL,
    GiaDichVu DECIMAL(18,2) NOT NULL,
    MoTaDichVu NVARCHAR(500),
    UrlAnhDichVu NVARCHAR(200)
);

-- ==============================
-- HÓA ĐƠN
-- ==============================
CREATE TABLE HoaDon (
    HoaDonID INT PRIMARY KEY IDENTITY(1,1),
    KhachHangID INT NOT NULL FOREIGN KEY REFERENCES KhachHang(KhachHangID),
    NgayLap DATETIME DEFAULT GETDATE(),
    TongTienHoaDon DECIMAL(18,2),
    TrangThaiHoaDon NVARCHAR(20)
        CHECK (TrangThaiHoaDon IN ('ChuaThanhToan', 'DaThanhToan'))
        DEFAULT 'ChuaThanhToan'
);

-- ==============================
-- HÓA ĐƠN - ĐẶT PHÒNG
-- ==============================
CREATE TABLE HoaDon_DatPhong (
    HoaDonDatPhongID INT PRIMARY KEY IDENTITY(1,1),
    HoaDonID INT NOT NULL FOREIGN KEY REFERENCES HoaDon(HoaDonID),
    DatPhongID INT NOT NULL FOREIGN KEY REFERENCES DatPhong(DatPhongID)
);

-- ==============================
-- THANH TOÁN (NHIỀU LẦN)
-- ==============================
CREATE TABLE ThanhToan (
    ThanhToanID INT PRIMARY KEY IDENTITY(1,1),
    HoaDonID INT NOT NULL FOREIGN KEY REFERENCES HoaDon(HoaDonID),
    KhachHangID INT NOT NULL FOREIGN KEY REFERENCES KhachHang(KhachHangID),

    LoaiThanhToan NVARCHAR(20)
        CHECK (LoaiThanhToan IN ('DatCoc', 'ThanhToanConLai')) NOT NULL,

    PhuongThucThanhToan NVARCHAR(50)
        CHECK (PhuongThucThanhToan IN ('TienMat', 'TheNganHang', 'ViDienTu')),

    NgayThanhToan DATETIME DEFAULT GETDATE(),

    TrangThaiThanhToan NVARCHAR(20)
        CHECK (TrangThaiThanhToan IN (
            'ThanhCong',
            'ThatBai',
            'DangXuLy'
        ))
        DEFAULT 'DangXuLy',

    SoTienThanhToan DECIMAL(18,2) NOT NULL
);

-- ==============================
-- ĐÁNH GIÁ
-- ==============================
CREATE TABLE DanhGia (
    DanhGiaID INT PRIMARY KEY IDENTITY(1,1),
    DatPhongID INT NOT NULL UNIQUE FOREIGN KEY REFERENCES DatPhong(DatPhongID),
    KhachHangID INT NOT NULL FOREIGN KEY REFERENCES KhachHang(KhachHangID),
    Diem INT CHECK (Diem BETWEEN 1 AND 5) NOT NULL,
    BinhLuan NVARCHAR(500),
    NgayDanhGia DATETIME DEFAULT GETDATE()
);
