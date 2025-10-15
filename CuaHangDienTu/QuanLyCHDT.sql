-- Xóa database nếu đã tồn tại
DROP DATABASE IF EXISTS QuanLyCHDT;
GO
use master
-- Tạo lại database
CREATE DATABASE QuanLyCHDT;
GO

USE QuanLyCHDT;
GO


-- Bảng Nhân Viên
CREATE TABLE tblNhanVien (
    manv INT PRIMARY KEY IDENTITY(1,1),
    holotnv NVARCHAR(50) NOT NULL,
    tennv NVARCHAR(10) NOT NULL,
    chucvunv NVARCHAR(20) NOT NULL,
    gioitinhnv NVARCHAR(3),
    diachinv NVARCHAR(100),
    sdtnv NVARCHAR(11),
    ngaysinhnv SMALLDATETIME
);
CREATE TABLE tblTaiKhoan (
    matk INT PRIMARY KEY IDENTITY(1,1),
    manv INT UNIQUE NOT NULL FOREIGN KEY REFERENCES tblNhanVien(manv),
    tendn NVARCHAR(30) NOT NULL UNIQUE,
    matkhau NVARCHAR(100) NOT NULL,
    vaitro NVARCHAR(20)
);
-- Bảng Khách hàng
CREATE TABLE tblKhach (
    mak INT PRIMARY KEY IDENTITY(1,1),
    tenk NVARCHAR(50) NOT NULL,
    gioitinhk NVARCHAR(3),
    sdtk NVARCHAR(11),
    ngaysinhk SMALLDATETIME
);

-- Bảng Nhà Cung Cấp
CREATE TABLE tblNCC (
    mancc INT PRIMARY KEY IDENTITY(1,1),
    tenncc NVARCHAR(50) NOT NULL,
    diachincc NVARCHAR(200),
    sdtncc NVARCHAR(11)
);

-- Bảng Sản Phẩm
CREATE TABLE tblSanPham (
    masp INT PRIMARY KEY IDENTITY(1,1),
    tensp NVARCHAR(50) NOT NULL,
    mancc INT FOREIGN KEY REFERENCES tblNCC(mancc),
    soluong FLOAT,
    gianhap FLOAT,
    giaban FLOAT,
	loaisp NVARCHAR(300),
    motasp NVARCHAR(300)
);

-- Bảng Hóa Đơn
CREATE TABLE tblHoaDon (
    mahd INT PRIMARY KEY IDENTITY(1,1),
    manv INT NOT NULL FOREIGN KEY REFERENCES tblNhanVien(manv),
    ngayban SMALLDATETIME,
    mak INT FOREIGN KEY REFERENCES tblKhach(mak),
    tongtien FLOAT
);

-- Bảng Chi Tiết Hóa Đơn
CREATE TABLE tblChiTietHD (
    mahd INT NOT NULL FOREIGN KEY REFERENCES tblHoaDon(mahd),
    masp INT NOT NULL FOREIGN KEY REFERENCES tblSanPham(masp),
    soluong FLOAT,
    dongia FLOAT,
    giamgia FLOAT,
    thanhtien FLOAT
);

-- Bảng Hóa Đơn Nhập
CREATE TABLE tblHoaDonNhap (
    mahdn INT PRIMARY KEY IDENTITY(1,1),
    maql INT NOT NULL FOREIGN KEY REFERENCES tblNhanVien(manv),
    ngayn SMALLDATETIME,
    mancc INT NOT NULL FOREIGN KEY REFERENCES tblNCC(mancc),
    tongtien FLOAT
);

-- Bảng Chi Tiết Hóa Đơn Nhập
CREATE TABLE tblCTHDNhap (
    mahdn INT NOT NULL FOREIGN KEY REFERENCES tblHoaDonNhap(mahdn),
    masp INT NOT NULL,
    soluongn FLOAT,
    dongian FLOAT,
    thanhtienn FLOAT
);

drop table tblTaiKhoan


---tblKhach
INSERT INTO tblKhach (tenk, gioitinhk, sdtk, ngaysinhk) VALUES
(N'Trần Văn A', N'Nam',  '0000111122','2000-01-01'),
(N'Trần Văn B', N'Nữ',   '0000111123','2000-09-08'),
(N'Trần Văn C', N'Nữ',   '0000111124','2000-03-16'),
(N'Trần Văn D', N'Nam',  '0000111142','2000-08-30'),
(N'Trần Văn E', N'Nam',  '0000111152','2000-05-15');


---tblNCC
INSERT INTO tblNCC (tenncc, diachincc, sdtncc) VALUES
('Intel', N'Lô I2, Đường D1, Thành phố Thủ Đức, TP. Hồ Chí Minh', '0213012412'),
('AMD', N'285 Cách Mạng Tháng Tám, Phường 12, Quận 10, TP. Hồ Chí Minh', '0313012412'),
('ASUS', N'6 Nguyễn Lâm, Phường 6, Quận 10, TP. Hồ Chí Minh', '0113012412'),
('Samsung', N'117-119 Lý Chính Thắng, Phường 7, Quận 3, TP. Hồ Chí Minh', '0908001122'),
('Apple', N'Trung tâm Apple Store, 115 Nguyễn Huệ, Quận 1, TP. Hồ Chí Minh', '0909002233'),
('LG', N'12 Nguyễn Văn Bảo, Phường 4, Gò Vấp, TP. Hồ Chí Minh', '0907003344'),
('Panasonic', N'170 Trần Phú, Phường 9, Quận 5, TP. Hồ Chí Minh', '0906004455'),
('Dell', N'95 Trần Hưng Đạo, Phường Cầu Ông Lãnh, Quận 1, TP. Hồ Chí Minh', '0905005566'),
('HP', N'24B Nguyễn Thị Minh Khai, Quận 1, TP. Hồ Chí Minh', '0904006677');



---tblNhanVien
INSERT INTO tblNhanVien (holotnv, tennv, chucvunv, gioitinhnv, diachinv, sdtnv, ngaysinhnv) VALUES
(N'Nguyễn Văn', N'An',     N'nhanvien', N'Nam',  N'123 Lê Lợi, Q1', '0901234567', '1990-05-10'),
(N'Trần Thị',   N'Bích',   N'nhanvien', N'Nữ',   N'45 Pasteur, Q3',  '0912345678', '1992-08-20'),
(N'Lê Hoàng',   N'Cường',  N'nhanvien', N'Nam',  N'12 Võ Văn Tần',   '0933456789', '1991-12-01'),
(N'Phạm Thị',   N'Diễm',   N'nhanvien', N'Nữ',   N'8 Lý Thường Kiệt','0964567890', '1993-03-18'),
(N'Võ Minh',    N'Quân',   N'quanly',   N'Nam',  N'70 Nguyễn Huệ',   '0975678901', '1985-07-22'),
(N'Trần Vĩ',    N'Khang',  N'quanly',   N'Nam',  N'99 Hai Bà Trưng', '0986789012', '2004-04-10');

INSERT INTO tblTaiKhoan (manv, tendn, matkhau, vaitro)VALUES 
(1, '1', 'e10adc3949ba59abbe56e057f20f883e', 'nhanvien'),
(2, '2', 'e10adc3949ba59abbe56e057f20f883e', 'quanly');


---tblSanPham
--- intel
INSERT INTO tblSanPham (tensp, mancc, soluong, gianhap, giaban, loaisp, motasp) VALUES
-- CPU Intel (loại: Linh kiện)
(N'Intel Core i3-12100F', 1, 20, 220.0, 260.0, N'Linh kiện', N'CPU 4 nhân 8 luồng, socket LGA1700'),
(N'Intel Core i5-12400F', 1, 30, 280.0, 330.0, N'Linh kiện', N'CPU 6 nhân 12 luồng, hiệu năng tốt'),
(N'Intel Core i7-12700K', 1, 15, 410.0, 490.0, N'Linh kiện', N'Dành cho game và thiết kế đồ họa'),
(N'Intel Core i9-12900K', 1, 10, 580.0, 680.0, N'Linh kiện', N'Hiệu năng cao, nhiều luồng xử lý'),
(N'Intel Pentium G6400', 1, 50, 90.0, 110.0, N'Linh kiện', N'Dành cho văn phòng'),

-- Thiết bị điện tử gia dụng
(N'Smart Tivi Samsung 43 inch 4K', 4, 10, 450.0, 520.0, N'Tivi', N'Tivi thông minh, độ phân giải 4K, điều khiển giọng nói'),
(N'Tủ lạnh LG Inverter 315L', 6, 5, 400.0, 480.0, N'Tủ lạnh', N'Ngăn đá trên, tiết kiệm điện, không đóng tuyết'),
(N'Máy giặt Panasonic 9kg', 7, 8, 300.0, 360.0, N'Máy giặt', N'Máy giặt cửa trên, lồng đứng, tiết kiệm nước'),
(N'Máy lạnh Daikin Inverter 1HP', 3, 6, 330.0, 400.0, N'Máy lạnh', N'Làm lạnh nhanh, tiết kiệm điện, khử mùi hiệu quả'),
(N'Máy hút bụi Electrolux Z1220', 3, 20, 90.0, 120.0, N'Thiết bị gia dụng', N'Hoạt động mạnh mẽ, bộ lọc HEPA, dây điện dài'),

-- Điện thoại & phụ kiện
(N'iPhone 14 Pro Max 128GB', 5, 15, 900.0, 1100.0, N'Điện thoại', N'Màn hình OLED, Face ID, camera 48MP'),
(N'Samsung Galaxy A54 5G', 4, 25, 320.0, 390.0, N'Điện thoại', N'Màn 120Hz, pin 5000mAh, sạc nhanh'),
(N'Tai nghe AirPods Pro 2', 5, 30, 180.0, 230.0, N'Phụ kiện', N'Chống ồn chủ động, sạc MagSafe'),
(N'Bàn phím cơ AKKO 3068', 3, 40, 70.0, 95.0, N'Phụ kiện', N'Keycap PBT, switch Gateron, nhỏ gọn'),
(N'Màn hình LG 24 inch FHD', 6, 20, 120.0, 155.0, N'Màn hình', N'Tấm nền IPS, tần số 75Hz, viền mỏng'),

-- Laptop & thiết bị văn phòng
(N'Laptop Dell Inspiron 15', 8, 12, 550.0, 650.0, N'Laptop', N'CPU Intel i5, RAM 8GB, SSD 512GB'),
(N'Máy in HP LaserJet 107W', 9, 10, 130.0, 170.0, N'Thiết bị văn phòng', N'In laser đen trắng, kết nối WiFi'),
(N'Router WiFi TP-Link Archer C6', 2, 50, 35.0, 49.0, N'Thiết bị mạng', N'WiFi AC1200, 2 băng tần, MU-MIMO');




-- Tháng 6
INSERT INTO tblHoaDon (manv, ngayban, mak, tongtien) VALUES
(2, '2024-06-10', 4, 880.0);

-- Tháng 7
INSERT INTO tblHoaDon (manv, ngayban, mak, tongtien) VALUES
(1, '2024-07-05', 5, 750.0);
