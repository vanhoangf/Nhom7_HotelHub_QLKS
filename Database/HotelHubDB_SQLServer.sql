/* HotelHub XML - SQL Server database */
USE master;
GO
IF DB_ID('HotelHubDB') IS NOT NULL
BEGIN
    ALTER DATABASE HotelHubDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE HotelHubDB;
END
GO
CREATE DATABASE HotelHubDB;
GO
USE HotelHubDB;
GO
SET DATEFORMAT ymd;
GO

CREATE TABLE TaiKhoan(
    MaTK VARCHAR(10) NOT NULL PRIMARY KEY,
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhauHash NVARCHAR(255) NOT NULL,
    HoTen NVARCHAR(100) NOT NULL,
    VaiTro VARCHAR(20) NOT NULL CHECK (VaiTro IN ('ADMIN','LE_TAN')),
    TrangThai BIT NOT NULL DEFAULT 1,
    NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
GO
CREATE TABLE KhachHang(
    MaKH VARCHAR(10) NOT NULL PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SDT VARCHAR(15) NULL,
    Email VARCHAR(100) NULL,
    CCCD VARCHAR(20) NULL UNIQUE,
    DiaChi NVARCHAR(200) NULL,
    NgayTao DATETIME2 NOT NULL DEFAULT SYSDATETIME()
);
GO
CREATE TABLE LoaiPhong(
    MaLoai VARCHAR(10) NOT NULL PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL CHECK(DonGia>=0),
    SucChua INT NOT NULL CHECK(SucChua>0),
    MoTa NVARCHAR(500) NULL
);
GO
CREATE TABLE Phong(
    MaPhong VARCHAR(10) NOT NULL PRIMARY KEY,
    TenPhong NVARCHAR(100) NOT NULL,
    MaLoai VARCHAR(10) NOT NULL,
    Tang INT NULL CHECK(Tang IS NULL OR Tang>=0),
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'Trống' CHECK(TrangThai IN(N'Trống',N'Đang sử dụng',N'Bảo trì')),
    GhiChu NVARCHAR(300) NULL,
    CONSTRAINT FK_Phong_LoaiPhong FOREIGN KEY(MaLoai) REFERENCES LoaiPhong(MaLoai)
);
GO
CREATE TABLE DichVu(
    MaDV VARCHAR(10) NOT NULL PRIMARY KEY,
    TenDV NVARCHAR(100) NOT NULL,
    DonGia DECIMAL(18,2) NOT NULL CHECK(DonGia>=0),
    DonViTinh NVARCHAR(50) NOT NULL,
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'Đang cung cấp' CHECK(TrangThai IN(N'Đang cung cấp',N'Ngừng cung cấp'))
);
GO
CREATE TABLE DatPhong(
    MaDatPhong VARCHAR(12) NOT NULL PRIMARY KEY,
    MaKH VARCHAR(10) NOT NULL,
    MaPhong VARCHAR(10) NOT NULL,
    NgayDat DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    NgayNhan DATETIME2 NOT NULL,
    NgayTra DATETIME2 NOT NULL,
    SoNguoi INT NOT NULL DEFAULT 1 CHECK(SoNguoi>0),
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'Đã đặt' CHECK(TrangThai IN(N'Đã đặt',N'Đã nhận phòng',N'Đã trả phòng',N'Đã hủy')),
    GhiChu NVARCHAR(500) NULL,
    CONSTRAINT CK_DatPhong_Ngay CHECK(NgayTra>NgayNhan),
    CONSTRAINT FK_DatPhong_KhachHang FOREIGN KEY(MaKH) REFERENCES KhachHang(MaKH),
    CONSTRAINT FK_DatPhong_Phong FOREIGN KEY(MaPhong) REFERENCES Phong(MaPhong)
);
GO
CREATE TABLE ChiTietDichVu(
    MaCTDV INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaDatPhong VARCHAR(12) NOT NULL,
    MaDV VARCHAR(10) NOT NULL,
    SoLuong INT NOT NULL CHECK(SoLuong>0),
    DonGia DECIMAL(18,2) NOT NULL CHECK(DonGia>=0),
    NgaySuDung DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT FK_ChiTietDichVu_DatPhong FOREIGN KEY(MaDatPhong) REFERENCES DatPhong(MaDatPhong),
    CONSTRAINT FK_ChiTietDichVu_DichVu FOREIGN KEY(MaDV) REFERENCES DichVu(MaDV)
);
GO
CREATE TABLE HoaDon(
    MaHoaDon VARCHAR(12) NOT NULL PRIMARY KEY,
    MaDatPhong VARCHAR(12) NOT NULL UNIQUE,
    NgayLap DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    TrangThaiThanhToan VARCHAR(30) NOT NULL DEFAULT 'CHUA_THANH_TOAN' CHECK(TrangThaiThanhToan IN('CHUA_THANH_TOAN','DA_THANH_TOAN')),
    NgayThanhToan DATETIME2 NULL,
    GhiChu NVARCHAR(500) NULL,
    CONSTRAINT FK_HoaDon_DatPhong FOREIGN KEY(MaDatPhong) REFERENCES DatPhong(MaDatPhong)
);
GO

CREATE INDEX IX_Phong_MaLoai ON Phong(MaLoai);
CREATE INDEX IX_DatPhong_MaKH ON DatPhong(MaKH);
CREATE INDEX IX_DatPhong_MaPhong ON DatPhong(MaPhong);
CREATE INDEX IX_ChiTietDichVu_MaDatPhong ON ChiTietDichVu(MaDatPhong);
CREATE INDEX IX_ChiTietDichVu_MaDV ON ChiTietDichVu(MaDV);
GO

/* SHA-256: admin123 / letan123 */
INSERT INTO TaiKhoan(MaTK,TenDangNhap,MatKhauHash,HoTen,VaiTro) VALUES
('TK001','admin','240BE518FABD2724DDB6F04EEB1DA5967448D7E831C08C8FA822809F74C720A9',N'Hồ Văn Hoàng','ADMIN'),
('TK002','letan','C5983678539C3F4FADCBD93F59570758F18698A4807B78ED63708F12F199B465',N'Văn Hoàng','LE_TAN');
GO
INSERT INTO KhachHang(MaKH,HoTen,SDT,Email,CCCD,DiaChi) VALUES
('KH001',N'Nguyễn Văn An','0901234567','an@gmail.com','048204001001',N'Đà Nẵng'),
('KH002',N'Trần Thị Bình','0912345678','binh@gmail.com','048204001002',N'Quảng Nam'),
('KH003',N'Lê Minh Cường','0934567890','cuong@gmail.com','048204001003',N'Huế'),
('KH004',N'Phạm Ngọc Dung','0987654321','dung@gmail.com','048204001004',N'Quảng Ngãi');
GO
INSERT INTO LoaiPhong(MaLoai,TenLoai,DonGia,SucChua,MoTa) VALUES
('STD',N'Standard',550000,2,N'Phòng tiêu chuẩn'),
('DLX',N'Deluxe',900000,3,N'Phòng cao cấp'),
('STE',N'Suite',1500000,4,N'Phòng hạng sang');
GO
INSERT INTO Phong(MaPhong,TenPhong,MaLoai,Tang,TrangThai) VALUES
('P101',N'Phòng 101','STD',1,N'Trống'),('P102',N'Phòng 102','STD',1,N'Trống'),
('P201',N'Phòng 201','DLX',2,N'Trống'),('P202',N'Phòng 202','DLX',2,N'Bảo trì'),
('P301',N'Phòng 301','STE',3,N'Trống'),('P302',N'Phòng 302','STE',3,N'Trống');
GO
INSERT INTO DichVu(MaDV,TenDV,DonGia,DonViTinh,TrangThai) VALUES
('DV01',N'Ăn sáng',100000,N'Suất',N'Đang cung cấp'),('DV02',N'Giặt ủi',150000,N'Lần',N'Đang cung cấp'),
('DV03',N'Đưa đón sân bay',300000,N'Chuyến',N'Đang cung cấp'),('DV04',N'Minibar',120000,N'Phần',N'Đang cung cấp'),
('DV05',N'Spa',500000,N'Lần',N'Đang cung cấp');
GO
INSERT INTO DatPhong(MaDatPhong,MaKH,MaPhong,NgayDat,NgayNhan,NgayTra,SoNguoi,TrangThai,GhiChu) VALUES
('DP001','KH001','P201','2026-11-10 09:00','2026-11-15 14:00','2026-11-17 12:00',2,N'Đã trả phòng',N'Khách yêu cầu phòng yên tĩnh'),
('DP002','KH002','P101','2026-11-12 10:30','2026-11-18 14:00','2026-11-20 12:00',2,N'Đã đặt',NULL),
('DP003','KH003','P301','2026-11-13 08:00','2026-11-21 14:00','2026-11-24 12:00',3,N'Đã đặt',N'Chuẩn bị thêm giường phụ'),
('DP004','KH004','P102','2026-11-14 15:00','2026-11-25 14:00','2026-11-27 12:00',1,N'Đã đặt',NULL);
GO
INSERT INTO ChiTietDichVu(MaDatPhong,MaDV,SoLuong,DonGia,NgaySuDung) VALUES
('DP001','DV01',2,100000,'2026-11-16 07:00'),('DP001','DV02',1,150000,'2026-11-16 09:00'),('DP001','DV04',2,120000,'2026-11-16 20:00'),
('DP002','DV01',2,100000,'2026-11-19 07:00'),('DP003','DV03',1,300000,'2026-11-21 10:00'),('DP003','DV05',2,500000,'2026-11-22 16:00');
GO
INSERT INTO HoaDon(MaHoaDon,MaDatPhong,NgayLap,TrangThaiThanhToan,NgayThanhToan) VALUES
('HD001','DP001','2026-11-17 11:30','DA_THANH_TOAN','2026-11-17 11:35'),
('HD002','DP002','2026-11-18 15:00','CHUA_THANH_TOAN',NULL),
('HD003','DP003','2026-11-21 15:00','CHUA_THANH_TOAN',NULL);
GO

CREATE VIEW vw_DatPhongChiTiet AS
SELECT dp.MaDatPhong,kh.MaKH,kh.HoTen AS TenKhachHang,kh.SDT,p.MaPhong,p.TenPhong,lp.MaLoai,lp.TenLoai,lp.DonGia AS DonGiaPhong,
       dp.NgayDat,dp.NgayNhan,dp.NgayTra,DATEDIFF(DAY,dp.NgayNhan,dp.NgayTra) AS SoDem,dp.SoNguoi,dp.TrangThai,dp.GhiChu
FROM DatPhong dp JOIN KhachHang kh ON dp.MaKH=kh.MaKH JOIN Phong p ON dp.MaPhong=p.MaPhong JOIN LoaiPhong lp ON p.MaLoai=lp.MaLoai;
GO
CREATE VIEW vw_HoaDonTongHop AS
SELECT hd.MaHoaDon,dp.MaDatPhong,kh.MaKH,kh.HoTen AS TenKhachHang,p.MaPhong,p.TenPhong,lp.TenLoai,dp.NgayNhan,dp.NgayTra,
       DATEDIFF(DAY,dp.NgayNhan,dp.NgayTra) AS SoDem,
       CAST(DATEDIFF(DAY,dp.NgayNhan,dp.NgayTra)*lp.DonGia AS DECIMAL(18,2)) AS TienPhong,
       CAST(ISNULL(SUM(ct.SoLuong*ct.DonGia),0) AS DECIMAL(18,2)) AS TienDichVu,
       CAST(DATEDIFF(DAY,dp.NgayNhan,dp.NgayTra)*lp.DonGia+ISNULL(SUM(ct.SoLuong*ct.DonGia),0) AS DECIMAL(18,2)) AS TongTien,
       hd.NgayLap,hd.TrangThaiThanhToan,hd.NgayThanhToan
FROM HoaDon hd JOIN DatPhong dp ON hd.MaDatPhong=dp.MaDatPhong JOIN KhachHang kh ON dp.MaKH=kh.MaKH
JOIN Phong p ON dp.MaPhong=p.MaPhong JOIN LoaiPhong lp ON p.MaLoai=lp.MaLoai LEFT JOIN ChiTietDichVu ct ON dp.MaDatPhong=ct.MaDatPhong
GROUP BY hd.MaHoaDon,dp.MaDatPhong,kh.MaKH,kh.HoTen,p.MaPhong,p.TenPhong,lp.TenLoai,lp.DonGia,dp.NgayNhan,dp.NgayTra,hd.NgayLap,hd.TrangThaiThanhToan,hd.NgayThanhToan;
GO

SELECT * FROM vw_DatPhongChiTiet;
SELECT * FROM vw_HoaDonTongHop;
GO
