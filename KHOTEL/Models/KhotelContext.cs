using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace KHOTEL.Models;

public partial class KhotelContext : DbContext
{
    public KhotelContext()
    {
    }

    public KhotelContext(DbContextOptions<KhotelContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AnhPhong> AnhPhongs { get; set; }

    public virtual DbSet<DanhGium> DanhGia { get; set; }

    public virtual DbSet<DatPhong> DatPhongs { get; set; }

    public virtual DbSet<DichVu> DichVus { get; set; }

    public virtual DbSet<HoaDon> HoaDons { get; set; }

    public virtual DbSet<HoaDonDatPhong> HoaDonDatPhongs { get; set; }

    public virtual DbSet<HoanTien> HoanTiens { get; set; }

    public virtual DbSet<KhachHang> KhachHangs { get; set; }

    public virtual DbSet<LoaiPhong> LoaiPhongs { get; set; }

    public virtual DbSet<Phong> Phongs { get; set; }

    public virtual DbSet<TaiKhoan> TaiKhoans { get; set; }

    public virtual DbSet<ThanhToan> ThanhToans { get; set; }

    public virtual DbSet<ThongTinNganHangHoanTien> ThongTinNganHangHoanTiens { get; set; }

    public virtual DbSet<YeuCauHoanTien> YeuCauHoanTiens { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=YOUNGBOIZSITINH\\SQLEXPRESS;Initial Catalog=Khotel;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AnhPhong>(entity =>
        {
            entity.HasKey(e => e.AnhId).HasName("PK__AnhPhong__13C3343ECA473872");

            entity.ToTable("AnhPhong");

            entity.Property(e => e.AnhId).HasColumnName("AnhID");
            entity.Property(e => e.PhongId).HasColumnName("PhongID");
            entity.Property(e => e.UrlAnh).HasMaxLength(200);

            entity.HasOne(d => d.Phong).WithMany(p => p.AnhPhongs)
                .HasForeignKey(d => d.PhongId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__AnhPhong__PhongI__47DBAE45");
        });

        modelBuilder.Entity<DanhGium>(entity =>
        {
            entity.HasKey(e => e.DanhGiaId).HasName("PK__DanhGia__52C0CA25E92E6C56");

            entity.HasIndex(e => e.DatPhongId, "UQ__DanhGia__2A079D7C58FC3071").IsUnique();

            entity.Property(e => e.DanhGiaId).HasColumnName("DanhGiaID");
            entity.Property(e => e.BinhLuan).HasMaxLength(500);
            entity.Property(e => e.DatPhongId).HasColumnName("DatPhongID");
            entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");
            entity.Property(e => e.NgayDanhGia)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.DatPhong).WithOne(p => p.DanhGium)
                .HasForeignKey<DanhGium>(d => d.DatPhongId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DanhGia__DatPhon__7A672E12");

            entity.HasOne(d => d.KhachHang).WithMany(p => p.DanhGia)
                .HasForeignKey(d => d.KhachHangId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DanhGia__KhachHa__7B5B524B");
        });

        modelBuilder.Entity<DatPhong>(entity =>
        {
            entity.HasKey(e => e.DatPhongId).HasName("PK__DatPhong__2A079D7D8D5111CB");

            entity.ToTable("DatPhong");

            entity.Property(e => e.DatPhongId).HasColumnName("DatPhongID");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");
            entity.Property(e => e.NgayDat)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.NgayNhan).HasColumnType("datetime");
            entity.Property(e => e.NgayTra).HasColumnType("datetime");
            entity.Property(e => e.PhongId).HasColumnName("PhongID");
            entity.Property(e => e.TongTienDatPhong).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TrangThaiDatPhong)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("ChoXacNhan");
            entity.Property(e => e.TrangThaiHoanTien)
                .HasMaxLength(20)
                .HasDefaultValue("ChuaYeuCau");
            entity.Property(e => e.TrangThaiThanhToanDatPhong)
                .HasMaxLength(20)
                .HasDefaultValue("ChuaThanhToan");

            entity.HasOne(d => d.KhachHang).WithMany(p => p.DatPhongs)
                .HasForeignKey(d => d.KhachHangId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DatPhong__KhachH__4AB81AF0");

            entity.HasOne(d => d.Phong).WithMany(p => p.DatPhongs)
                .HasForeignKey(d => d.PhongId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__DatPhong__PhongI__4BAC3F29");
        });

        modelBuilder.Entity<DichVu>(entity =>
        {
            entity.HasKey(e => e.DichVuId).HasName("PK__DichVu__8DB8EDA16B0E5A61");

            entity.ToTable("DichVu");

            entity.Property(e => e.DichVuId).HasColumnName("DichVuID");
            entity.Property(e => e.GiaDichVu).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.MoTaDichVu).HasMaxLength(500);
            entity.Property(e => e.TenDichVu).HasMaxLength(100);
            entity.Property(e => e.UrlAnhDichVu).HasMaxLength(200);
        });

        modelBuilder.Entity<HoaDon>(entity =>
        {
            entity.HasKey(e => e.HoaDonId).HasName("PK__HoaDon__6956CE697C819E5E");

            entity.ToTable("HoaDon");

            entity.Property(e => e.HoaDonId).HasColumnName("HoaDonID");
            entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");
            entity.Property(e => e.NgayLap)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.TongTienHoaDon).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TrangThaiHoaDon)
                .HasMaxLength(20)
                .HasDefaultValue("ChuaThanhToan");

            entity.HasOne(d => d.KhachHang).WithMany(p => p.HoaDons)
                .HasForeignKey(d => d.KhachHangId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HoaDon__KhachHan__571DF1D5");
        });

        modelBuilder.Entity<HoaDonDatPhong>(entity =>
        {
            entity.HasKey(e => e.HoaDonDatPhongId).HasName("PK__HoaDon_D__19A0CEB3E191DE43");

            entity.ToTable("HoaDon_DatPhong");

            entity.Property(e => e.HoaDonDatPhongId).HasColumnName("HoaDonDatPhongID");
            entity.Property(e => e.DatPhongId).HasColumnName("DatPhongID");
            entity.Property(e => e.HoaDonId).HasColumnName("HoaDonID");

            entity.HasOne(d => d.DatPhong).WithMany(p => p.HoaDonDatPhongs)
                .HasForeignKey(d => d.DatPhongId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HoaDon_Da__DatPh__5DCAEF64");

            entity.HasOne(d => d.HoaDon).WithMany(p => p.HoaDonDatPhongs)
                .HasForeignKey(d => d.HoaDonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HoaDon_Da__HoaDo__5CD6CB2B");
        });

        modelBuilder.Entity<HoanTien>(entity =>
        {
            entity.HasKey(e => e.HoanTienId).HasName("PK__HoanTien__99692BD3CD3212C8");

            entity.ToTable("HoanTien");

            entity.Property(e => e.HoanTienId).HasColumnName("HoanTienID");
            entity.Property(e => e.GhiChu).HasMaxLength(500);
            entity.Property(e => e.NgayHoanTien)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.PhuongThucHoan).HasMaxLength(50);
            entity.Property(e => e.SoTienHoan).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TrangThaiHoan)
                .HasMaxLength(20)
                .HasDefaultValue("DangXuLy");
            entity.Property(e => e.YeuCauHoanTienId).HasColumnName("YeuCauHoanTienID");

            entity.HasOne(d => d.YeuCauHoanTien).WithMany(p => p.HoanTiens)
                .HasForeignKey(d => d.YeuCauHoanTienId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__HoanTien__YeuCau__72C60C4A");
        });

        modelBuilder.Entity<KhachHang>(entity =>
        {
            entity.HasKey(e => e.KhachHangId).HasName("PK__KhachHan__880F211BEDCF53F4");

            entity.ToTable("KhachHang");

            entity.HasIndex(e => e.UserId, "UQ__KhachHan__1788CCADA138F62D").IsUnique();

            entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");
            entity.Property(e => e.Cccd)
                .HasMaxLength(12)
                .IsUnicode(false)
                .HasColumnName("CCCD");
            entity.Property(e => e.DiaChi).HasMaxLength(200);
            entity.Property(e => e.GioiTinh).HasMaxLength(10);
            entity.Property(e => e.HoTen).HasMaxLength(100);
            entity.Property(e => e.NgaySinh).HasColumnType("datetime");
            entity.Property(e => e.SoDienThoai)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithOne(p => p.KhachHang)
                .HasForeignKey<KhachHang>(d => d.UserId)
                .HasConstraintName("FK__KhachHang__UserI__3E52440B");
        });

        modelBuilder.Entity<LoaiPhong>(entity =>
        {
            entity.HasKey(e => e.LoaiPhongId).HasName("PK__LoaiPhon__5768124DB1FBA938");

            entity.ToTable("LoaiPhong");

            entity.Property(e => e.LoaiPhongId).HasColumnName("LoaiPhongID");
            entity.Property(e => e.TenLoaiPhong).HasMaxLength(50);
        });

        modelBuilder.Entity<Phong>(entity =>
        {
            entity.HasKey(e => e.PhongId).HasName("PK__Phong__FC6699475F791410");

            entity.ToTable("Phong");

            entity.Property(e => e.PhongId).HasColumnName("PhongID");
            entity.Property(e => e.CoSoVatChat).HasMaxLength(500);
            entity.Property(e => e.GiaPhong).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.HuongPhong).HasMaxLength(100);
            entity.Property(e => e.LoaiGiuong).HasMaxLength(100);
            entity.Property(e => e.LoaiPhongId).HasColumnName("LoaiPhongID");
            entity.Property(e => e.MoTaPhong).HasMaxLength(500);
            entity.Property(e => e.SoPhong).HasMaxLength(10);
            entity.Property(e => e.Tang).HasMaxLength(10);
            entity.Property(e => e.TrangThaiPhong)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Trong");

            entity.HasOne(d => d.LoaiPhong).WithMany(p => p.Phongs)
                .HasForeignKey(d => d.LoaiPhongId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Phong__LoaiPhong__4316F928");
        });

        modelBuilder.Entity<TaiKhoan>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__TaiKhoan__1788CCAC8D6680AB");

            entity.ToTable("TaiKhoan");

            entity.HasIndex(e => e.Email, "UQ__TaiKhoan__A9D105342F053F5D").IsUnique();

            entity.Property(e => e.UserId).HasColumnName("UserID");
            entity.Property(e => e.DaXacNhan).HasDefaultValue(false);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.MaXacNhan).HasMaxLength(10);
            entity.Property(e => e.MatKhau).HasMaxLength(100);
            entity.Property(e => e.VaiTro)
                .HasMaxLength(20)
                .HasDefaultValue("KhachHang");
        });

        modelBuilder.Entity<ThanhToan>(entity =>
        {
            entity.HasKey(e => e.ThanhToanId).HasName("PK__ThanhToa__24A8D684FC364FE7");

            entity.ToTable("ThanhToan");

            entity.Property(e => e.ThanhToanId).HasColumnName("ThanhToanID");
            entity.Property(e => e.HoaDonId).HasColumnName("HoaDonID");
            entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");
            entity.Property(e => e.NgayThanhToan).HasColumnType("datetime");
            entity.Property(e => e.PhuongThucThanhToan).HasMaxLength(50);
            entity.Property(e => e.SoTienThanhToan).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TrangThaiThanhToan)
                .HasMaxLength(20)
                .HasDefaultValue("ChuaThanhToan");

            entity.HasOne(d => d.HoaDon).WithMany(p => p.ThanhToans)
                .HasForeignKey(d => d.HoaDonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ThanhToan__HoaDo__60A75C0F");

            entity.HasOne(d => d.KhachHang).WithMany(p => p.ThanhToans)
                .HasForeignKey(d => d.KhachHangId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ThanhToan__Khach__619B8048");
        });

        modelBuilder.Entity<ThongTinNganHangHoanTien>(entity =>
        {
            entity.HasKey(e => e.ThongTinNganHangId).HasName("PK__ThongTin__4A36F5533CC6BDE1");

            entity.ToTable("ThongTinNganHangHoanTien");

            entity.Property(e => e.ThongTinNganHangId).HasColumnName("ThongTinNganHangID");
            entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");
            entity.Property(e => e.NgayTao)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SoTaiKhoan).HasMaxLength(50);
            entity.Property(e => e.TenChuTaiKhoan).HasMaxLength(100);
            entity.Property(e => e.TenNganHang).HasMaxLength(100);

            entity.HasOne(d => d.KhachHang).WithMany(p => p.ThongTinNganHangHoanTiens)
                .HasForeignKey(d => d.KhachHangId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ThongTinN__Khach__6754599E");
        });

        modelBuilder.Entity<YeuCauHoanTien>(entity =>
        {
            entity.HasKey(e => e.YeuCauHoanTienId).HasName("PK__YeuCauHo__F5F93EDCF56DD359");

            entity.ToTable("YeuCauHoanTien");

            entity.Property(e => e.YeuCauHoanTienId).HasColumnName("YeuCauHoanTienID");
            entity.Property(e => e.AdminDuyetId).HasColumnName("AdminDuyetID");
            entity.Property(e => e.DatPhongId).HasColumnName("DatPhongID");
            entity.Property(e => e.KhachHangId).HasColumnName("KhachHangID");
            entity.Property(e => e.LyDoHuy).HasMaxLength(500);
            entity.Property(e => e.NgayDuyet).HasColumnType("datetime");
            entity.Property(e => e.NgayYeuCau)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.SoTienDaThanhToan).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SoTienDuocHoan).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.ThongTinNganHangId).HasColumnName("ThongTinNganHangID");
            entity.Property(e => e.TrangThaiYeuCau)
                .HasMaxLength(20)
                .HasDefaultValue("ChoDuyet");

            entity.HasOne(d => d.DatPhong).WithMany(p => p.YeuCauHoanTiens)
                .HasForeignKey(d => d.DatPhongId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__YeuCauHoa__DatPh__6B24EA82");

            entity.HasOne(d => d.KhachHang).WithMany(p => p.YeuCauHoanTiens)
                .HasForeignKey(d => d.KhachHangId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__YeuCauHoa__Khach__6C190EBB");

            entity.HasOne(d => d.ThongTinNganHang).WithMany(p => p.YeuCauHoanTiens)
                .HasForeignKey(d => d.ThongTinNganHangId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__YeuCauHoa__Thong__6D0D32F4");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
