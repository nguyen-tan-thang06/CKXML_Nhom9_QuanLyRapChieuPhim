-- =========================================================================
-- CƠ SỞ DỮ LIỆU QUẢN LÝ RẠP CHIẾU PHIM VÀ BÁN VÉ (NHÓM 09 - CÔNG NGHỆ XML)
-- Hệ quản trị: Microsoft SQL Server
-- =========================================================================

IF DB_ID(N'QLRapChieuPhim') IS NULL
BEGIN
    CREATE DATABASE QLRapChieuPhim;
END
GO

USE QLRapChieuPhim;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- Xóa bảng cũ theo thứ tự khóa ngoại (con -> cha) để chạy lại script an toàn
IF OBJECT_ID(N'dbo.Ve', N'U') IS NOT NULL DROP TABLE dbo.Ve;
IF OBJECT_ID(N'dbo.SuatChieu', N'U') IS NOT NULL DROP TABLE dbo.SuatChieu;
IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NOT NULL DROP TABLE dbo.TaiKhoan;
IF OBJECT_ID(N'dbo.PhongChieu', N'U') IS NOT NULL DROP TABLE dbo.PhongChieu;
IF OBJECT_ID(N'dbo.Phim', N'U') IS NOT NULL DROP TABLE dbo.Phim;
IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NOT NULL DROP TABLE dbo.NhanVien;
GO

-- 1. Bảng Nhân Viên
CREATE TABLE dbo.NhanVien (
    maNV        VARCHAR(10)   NOT NULL CONSTRAINT PK_NhanVien PRIMARY KEY,
    hoTen       NVARCHAR(50)  NOT NULL,
    gioiTinh    NVARCHAR(10)  NOT NULL CONSTRAINT CK_NhanVien_GioiTinh CHECK (gioiTinh IN (N'Nam', N'Nữ')),
    ngaySinh    DATE          NOT NULL,
    diaChi      NVARCHAR(100) NULL,
    soDienThoai VARCHAR(10)   NOT NULL,
    chucVu      NVARCHAR(50)  NOT NULL
);
GO

-- 2. Bảng Tài Khoản
CREATE TABLE dbo.TaiKhoan (
    tenDangNhap VARCHAR(20) NOT NULL CONSTRAINT PK_TaiKhoan PRIMARY KEY,
    matKhau     VARCHAR(64) NOT NULL,
    quyenHan    INT         NOT NULL CONSTRAINT CK_TaiKhoan_QuyenHan CHECK (quyenHan IN (1, 2)),
    maNV        VARCHAR(10) NOT NULL CONSTRAINT FK_TaiKhoan_NhanVien FOREIGN KEY REFERENCES dbo.NhanVien(maNV)
);
GO

-- 3. Bảng Phim
CREATE TABLE dbo.Phim (
    maPhim    VARCHAR(10)   NOT NULL CONSTRAINT PK_Phim PRIMARY KEY,
    tenPhim   NVARCHAR(100) NOT NULL,
    theLoai   NVARCHAR(50)  NULL,
    thoiLuong INT           NOT NULL CONSTRAINT CK_Phim_ThoiLuong CHECK (thoiLuong > 0),
    daoDien   NVARCHAR(50)  NULL,
    apPhich   NVARCHAR(200) NULL
);
GO

-- 4. Bảng Phòng Chiếu
CREATE TABLE dbo.PhongChieu (
    maPhong   VARCHAR(10)  NOT NULL CONSTRAINT PK_PhongChieu PRIMARY KEY,
    tenPhong  NVARCHAR(50) NOT NULL,
    soHang    INT          NOT NULL CONSTRAINT CK_PhongChieu_SoHang CHECK (soHang BETWEEN 1 AND 26),
    soCot     INT          NOT NULL CONSTRAINT CK_PhongChieu_SoCot CHECK (soCot BETWEEN 1 AND 30),
    tongSoGhe AS (soHang * soCot) PERSISTED
);
GO

-- 5. Bảng Suất Chiếu
CREATE TABLE dbo.SuatChieu (
    maSuat    VARCHAR(10)   NOT NULL CONSTRAINT PK_SuatChieu PRIMARY KEY,
    maPhim    VARCHAR(10)   NOT NULL CONSTRAINT FK_SuatChieu_Phim FOREIGN KEY REFERENCES dbo.Phim(maPhim),
    maPhong   VARCHAR(10)   NOT NULL CONSTRAINT FK_SuatChieu_PhongChieu FOREIGN KEY REFERENCES dbo.PhongChieu(maPhong),
    ngayChieu DATE          NOT NULL,
    gioBatDau TIME(0)       NOT NULL,
    giaVe     DECIMAL(18,0) NOT NULL CONSTRAINT CK_SuatChieu_GiaVe CHECK (giaVe >= 0)
);
GO

-- 6. Bảng Vé
CREATE TABLE dbo.Ve (
    maVe      VARCHAR(10)   NOT NULL CONSTRAINT PK_Ve PRIMARY KEY,
    maSuat    VARCHAR(10)   NOT NULL CONSTRAINT FK_Ve_SuatChieu FOREIGN KEY REFERENCES dbo.SuatChieu(maSuat),
    maNV      VARCHAR(10)   NOT NULL CONSTRAINT FK_Ve_NhanVien FOREIGN KEY REFERENCES dbo.NhanVien(maNV),
    viTriGhe  VARCHAR(3)    NOT NULL,
    giaVe     DECIMAL(18,0) NOT NULL CONSTRAINT CK_Ve_GiaVe CHECK (giaVe >= 0),
    ngayBan   DATETIME      NOT NULL,
    CONSTRAINT UQ_Ve_Suat_Ghe UNIQUE (maSuat, viTriGhe)
);
GO

-- =========================================================================
-- DỮ LIỆU MẪU (KHỚP 100% VỚI 6 FILE XML TRONG THƯ MỤC DATA)
-- =========================================================================

INSERT INTO dbo.NhanVien (maNV, hoTen, gioiTinh, ngaySinh, diaChi, soDienThoai, chucVu) VALUES
('NV001', N'Nguyễn Văn An',  N'Nam', '1995-03-15', N'123 Lê Lợi, Quận 1, TP.HCM',             '0901234567', N'Quản lý rạp'),
('NV002', N'Trần Thị Bích',  N'Nữ',  '2000-07-22', N'45 Nguyễn Huệ, Quận 1, TP.HCM',           '0912345678', N'Nhân viên bán vé'),
('NV003', N'Lê Hoàng Nam',   N'Nam', '1999-11-10', N'78 Điện Biên Phủ, Bình Thạnh, TP.HCM',    '0987654321', N'Nhân viên bán vé');
GO

-- admin / admin123, nhanvien1 / 123456 (SHA-256)
INSERT INTO dbo.TaiKhoan (tenDangNhap, matKhau, quyenHan, maNV) VALUES
('admin',     '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9', 1, 'NV001'),
('nhanvien1', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 2, 'NV002');
GO

INSERT INTO dbo.Phim (maPhim, tenPhim, theLoai, thoiLuong, daoDien, apPhich) VALUES
('P001', N'Mai',                             N'Tâm lý, Tình cảm',              131, N'Trấn Thành',       N'Images/Posters/P001.jpg'),
('P002', N'Lật Mặt 7: Một Điều Ước',         N'Gia đình, Hài',                 138, N'Lý Hải',           N'Images/Posters/P002.jpg'),
('P003', N'Dune: Hành Tinh Cát - Phần 2',    N'Khoa học viễn tưởng, Hành động',166, N'Denis Villeneuve', N'Images/Posters/P003.jpg'),
('P004', N'Kung Fu Panda 4',                 N'Hoạt hình, Hài, Phiêu lưu',      94, N'Mike Mitchell',    N'Images/Posters/P004.jpg'),
('P005', N'Exhuma: Quật Mộ Trùng Ma',        N'Kinh dị, Bí ẩn',                134, N'Jang Jae-hyun',    N'Images/Posters/P005.jpg');
GO

INSERT INTO dbo.PhongChieu (maPhong, tenPhong, soHang, soCot) VALUES
('PC01', N'Phòng Chiếu 01 (IMAX)',     8, 10),
('PC02', N'Phòng Chiếu 02 (Standard)', 6,  8),
('PC03', N'Phòng Chiếu 03 (VIP)',      5,  6);
GO

INSERT INTO dbo.SuatChieu (maSuat, maPhim, maPhong, ngayChieu, gioBatDau, giaVe) VALUES
('SC001', 'P001', 'PC01', '2026-11-12', '09:00:00',  90000),
('SC002', 'P003', 'PC01', '2026-11-12', '13:00:00', 110000),
('SC003', 'P002', 'PC02', '2026-11-12', '10:00:00',  85000),
('SC004', 'P004', 'PC02', '2026-11-12', '14:00:00',  80000),
('SC005', 'P005', 'PC03', '2026-11-13', '19:00:00', 120000);
GO

INSERT INTO dbo.Ve (maVe, maSuat, maNV, viTriGhe, giaVe, ngayBan) VALUES
('V0001', 'SC001', 'NV002', 'A01',  90000, '2026-11-12T08:30:00'),
('V0002', 'SC001', 'NV002', 'A02',  90000, '2026-11-12T08:30:00'),
('V0003', 'SC001', 'NV002', 'D05',  90000, '2026-11-12T08:40:15'),
('V0004', 'SC002', 'NV002', 'C04', 110000, '2026-11-12T10:15:00'),
('V0005', 'SC002', 'NV002', 'C05', 110000, '2026-11-12T10:15:00'),
('V0006', 'SC003', 'NV003', 'B03',  85000, '2026-11-12T09:20:30'),
('V0007', 'SC001', 'NV001', 'D08',  90000, '2026-12-08T12:07:10'),
('V0008', 'SC001', 'NV001', 'C08',  90000, '2026-12-08T12:12:08'),
('V0009', 'SC001', 'NV001', 'B07',  90000, '2026-12-08T12:12:30'),
('V0010', 'SC002', 'NV002', 'B07', 110000, '2026-12-08T12:15:10'),
('V0011', 'SC003', 'NV001', 'A04',  85000, '2026-12-08T12:17:29'),
('V0012', 'SC001', 'NV001', 'C04',  90000, '2026-12-08T12:31:02'),
('V0013', 'SC001', 'NV001', 'B05',  90000, '2026-12-08T16:12:43'),
('V0014', 'SC001', 'NV001', 'B06',  90000, '2026-12-08T21:06:39');
GO
