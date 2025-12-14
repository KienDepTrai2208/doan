CREATE DATABASE Khotel;
GO

USE Khotel;
GO

-- ==============================
-- BẢNG TÀI KHOẢN
-- ==============================
CREATE TABLE TaiKhoan (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    MatKhau NVARCHAR(100) NOT NULL,
    VaiTro NVARCHAR(20) NOT NULL
        CONSTRAINT DF_TaiKhoan_VaiTro DEFAULT 'KhachHang'
        CHECK (VaiTro IN ('Admin', 'KhachHang')),
    MaXacNhan NVARCHAR(10),
    DaXacNhan BIT DEFAULT 0
);

-- ==============================
-- BẢNG KHÁCH HÀNG
-- ==============================
CREATE TABLE KhachHang (
    KhachHangID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT UNIQUE
        FOREIGN KEY REFERENCES TaiKhoan(UserID),
    HoTen NVARCHAR(100) NOT NULL,
    CCCD VARCHAR(12) NOT NULL,
    NgaySinh DATETIME NOT NULL,
    GioiTinh NVARCHAR(10) NOT NULL,
    SoDienThoai VARCHAR(15) NOT NULL,
    DiaChi NVARCHAR(200) NOT NULL
);

-- ==============================
-- BẢNG LOẠI PHÒNG
-- ==============================
CREATE TABLE LoaiPhong (
    LoaiPhongID INT IDENTITY(1,1) PRIMARY KEY,
    TenLoaiPhong NVARCHAR(50) NOT NULL
);

-- ==============================
-- BẢNG PHÒNG
-- ==============================
CREATE TABLE Phong (
    PhongID INT IDENTITY(1,1) PRIMARY KEY,
    SoPhong NVARCHAR(10) NOT NULL,
    Tang NVARCHAR(10) NOT NULL,
    LoaiPhongID INT NOT NULL
        FOREIGN KEY REFERENCES LoaiPhong(LoaiPhongID),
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
-- BẢNG ẢNH PHÒNG
-- ==============================
CREATE TABLE AnhPhong (
    AnhID INT IDENTITY(1,1) PRIMARY KEY,
    PhongID INT NOT NULL
        FOREIGN KEY REFERENCES Phong(PhongID),
    UrlAnh NVARCHAR(200) NOT NULL
);

-- ==============================
-- BẢNG ĐẶT PHÒNG
-- ==============================
CREATE TABLE DatPhong (
    DatPhongID INT IDENTITY(1,1) PRIMARY KEY,
    KhachHangID INT NOT NULL
        FOREIGN KEY REFERENCES KhachHang(KhachHangID),
    PhongID INT NOT NULL
        FOREIGN KEY REFERENCES Phong(PhongID),
    NgayDat DATETIME NOT NULL DEFAULT GETDATE(),
    NgayNhan DATETIME NOT NULL,
    NgayTra DATETIME NOT NULL,

    TrangThaiDatPhong VARCHAR(20)
        CHECK (TrangThaiDatPhong IN (
            'ChoXacNhan',
            'DaXacNhan',
            'DaNhanPhong',
            'DaTraPhong',
            'HoanThanh',
            'Huy'
        ))
        DEFAULT 'ChoXacNhan',

    TrangThaiThanhToanDatPhong NVARCHAR(20)
        CHECK (TrangThaiThanhToanDatPhong IN ('ChuaThanhToan', 'DaThanhToan'))
        DEFAULT 'ChuaThanhToan',

    TrangThaiHoanTien NVARCHAR(20)
        CHECK (TrangThaiHoanTien IN (
            'ChuaYeuCau',
            'ChoDuyet',
            'DaDuyet',
            'DaHoanTien',
            'TuChoi'
        ))
        DEFAULT 'ChuaYeuCau',

    GhiChu NVARCHAR(500),
    TongTienDatPhong DECIMAL(18,2) NOT NULL
);

/*SELECT name
FROM sys.check_constraints
WHERE parent_object_id = OBJECT_ID('DatPhong')
  AND definition LIKE '%TrangThaiHoanTien%';

ALTER TABLE DatPhong
DROP CONSTRAINT CK__DatPhong__TrangT__5165187F;

ALTER TABLE DatPhong
ADD CONSTRAINT CK_DatPhong_TrangThaiHoanTien
CHECK (TrangThaiHoanTien IN (
    N'ChuaYeuCau',
    N'ChoDuyet',
    N'DaDuyet',
    N'DaHoanTien',
    N'TuChoi'
));*/



-- ==============================
-- BẢNG DỊCH VỤ
-- ==============================
CREATE TABLE DichVu (
    DichVuID INT IDENTITY(1,1) PRIMARY KEY,
    TenDichVu NVARCHAR(100) NOT NULL,
    GiaDichVu DECIMAL(18,2) NOT NULL,
    MoTaDichVu NVARCHAR(500),
    UrlAnhDichVu NVARCHAR(200)
);

-- ==============================
-- BẢNG HÓA ĐƠN
-- ==============================
CREATE TABLE HoaDon (
    HoaDonID INT IDENTITY(1,1) PRIMARY KEY,
    KhachHangID INT NOT NULL
        FOREIGN KEY REFERENCES KhachHang(KhachHangID),
    NgayLap DATETIME DEFAULT GETDATE(),
    TongTienHoaDon DECIMAL(18,2),
    TrangThaiHoaDon NVARCHAR(20)
        CHECK (TrangThaiHoaDon IN ('ChuaThanhToan', 'DaThanhToan'))
        DEFAULT 'ChuaThanhToan'
);

-- ==============================
-- BẢNG HÓA ĐƠN - ĐẶT PHÒNG
-- ==============================
CREATE TABLE HoaDon_DatPhong (
    HoaDonDatPhongID INT IDENTITY(1,1) PRIMARY KEY,
    HoaDonID INT NOT NULL
        FOREIGN KEY REFERENCES HoaDon(HoaDonID),
    DatPhongID INT NOT NULL
        FOREIGN KEY REFERENCES DatPhong(DatPhongID)
);

-- ==============================
-- BẢNG THANH TOÁN
-- ==============================
CREATE TABLE ThanhToan (
    ThanhToanID INT IDENTITY(1,1) PRIMARY KEY,
    HoaDonID INT NOT NULL
        FOREIGN KEY REFERENCES HoaDon(HoaDonID),
    KhachHangID INT NOT NULL
        FOREIGN KEY REFERENCES KhachHang(KhachHangID),

    PhuongThucThanhToan NVARCHAR(50)
        CHECK (PhuongThucThanhToan IN ('TienMat', 'TheNganHang', 'ViDienTu')),

    NgayThanhToan DATETIME NULL,

    TrangThaiThanhToan NVARCHAR(20)
        CHECK (TrangThaiThanhToan IN (
            'ThanhCong',
            'ThatBai',
            'DangXuLy',
            'ChuaThanhToan'
        ))
        DEFAULT 'ChuaThanhToan',

    SoTienThanhToan DECIMAL(18,2) NOT NULL
);

-- ==============================
-- BẢNG THÔNG TIN NGÂN HÀNG HOÀN TIỀN
-- ==============================
CREATE TABLE ThongTinNganHangHoanTien (
    ThongTinNganHangID INT IDENTITY(1,1) PRIMARY KEY,
    KhachHangID INT NOT NULL
        FOREIGN KEY REFERENCES KhachHang(KhachHangID),
    TenNganHang NVARCHAR(100) NOT NULL,
    SoTaiKhoan NVARCHAR(50) NOT NULL,
    TenChuTaiKhoan NVARCHAR(100) NOT NULL,
    NgayTao DATETIME DEFAULT GETDATE()
);

-- ==============================
-- BẢNG YÊU CẦU HOÀN TIỀN
-- ==============================
CREATE TABLE YeuCauHoanTien (
    YeuCauHoanTienID INT IDENTITY(1,1) PRIMARY KEY,
    DatPhongID INT NOT NULL
        FOREIGN KEY REFERENCES DatPhong(DatPhongID),
    KhachHangID INT NOT NULL
        FOREIGN KEY REFERENCES KhachHang(KhachHangID),
    ThongTinNganHangID INT NOT NULL
        FOREIGN KEY REFERENCES ThongTinNganHangHoanTien(ThongTinNganHangID),

    NgayYeuCau DATETIME DEFAULT GETDATE(),
    LyDoHuy NVARCHAR(500),

    SoTienDaThanhToan DECIMAL(18,2) NOT NULL,
    SoTienDuocHoan DECIMAL(18,2) NOT NULL,

    TrangThaiYeuCau NVARCHAR(20)
        CHECK (TrangThaiYeuCau IN ('ChoDuyet', 'DaDuyet', 'TuChoi', 'HoanThanh'))
        DEFAULT 'ChoDuyet',

    NgayDuyet DATETIME NULL,
    AdminDuyetID INT NULL
);



/*SELECT name
FROM sys.check_constraints
WHERE parent_object_id = OBJECT_ID('YeuCauHoanTien')
  AND definition LIKE '%TrangThaiYeuCau%';


ALTER TABLE YeuCauHoanTien
DROP CONSTRAINT CK__YeuCauHoa__Trang__6EF57B66;

ALTER TABLE YeuCauHoanTien
ADD CONSTRAINT CK__YeuCauHoa__Trang__6EF57B66
CHECK (TrangThaiYeuCau IN ('ChoDuyet', 'DaDuyet', 'TuChoi', 'HoanThanh'));*/




-- ==============================
-- BẢNG HOÀN TIỀN
-- ==============================
CREATE TABLE HoanTien (
    HoanTienID INT IDENTITY(1,1) PRIMARY KEY,
    YeuCauHoanTienID INT NOT NULL
        FOREIGN KEY REFERENCES YeuCauHoanTien(YeuCauHoanTienID),

    NgayHoanTien DATETIME DEFAULT GETDATE(),
    SoTienHoan DECIMAL(18,2) NOT NULL,

    PhuongThucHoan NVARCHAR(50)
        CHECK (PhuongThucHoan IN ('ChuyenKhoan', 'TienMat')),

    TrangThaiHoan NVARCHAR(20)
        CHECK (TrangThaiHoan IN ('DangXuLy', 'ThanhCong', 'ThatBai'))
        DEFAULT 'DangXuLy',

    GhiChu NVARCHAR(500)
);

-- ==============================
-- BẢNG ĐÁNH GIÁ
-- ==============================
CREATE TABLE DanhGia (
    DanhGiaID INT IDENTITY(1,1) PRIMARY KEY,
    DatPhongID INT NOT NULL UNIQUE
        FOREIGN KEY REFERENCES DatPhong(DatPhongID),
    KhachHangID INT NOT NULL
        FOREIGN KEY REFERENCES KhachHang(KhachHangID),
    Diem INT NOT NULL CHECK (Diem BETWEEN 1 AND 5),
    BinhLuan NVARCHAR(500),
    NgayDanhGia DATETIME DEFAULT GETDATE()
);