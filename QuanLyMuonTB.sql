CREATE DATABASE QuanLyMuonTB;
GO

USE QuanLyMuonTB;
GO

CREATE TABLE KHOA (
    MAKHOA CHAR(5) PRIMARY KEY,
    TENKHOA NVARCHAR(100)
);

CREATE TABLE NGANH (
    MANGANH CHAR(5) PRIMARY KEY,
    TENNGANH NVARCHAR(100)
);

CREATE TABLE SINHVIEN (
    MASV CHAR(8) PRIMARY KEY,    
    TENSV NVARCHAR(100),
    SDT VARCHAR(15),
    NGAYSINH DATE,
    GIOITINH NVARCHAR(10), 
    EMAIL VARCHAR(100) NOT NULL UNIQUE,
    DIACHI NVARCHAR(200),
    MAKHOA CHAR(5),
    MANGANH CHAR(5),
    FOREIGN KEY (MAKHOA) REFERENCES KHOA(MAKHOA),
    FOREIGN KEY (MANGANH) REFERENCES NGANH(MANGANH)
);

CREATE TABLE NHANVIEN (
    MANV CHAR(8) PRIMARY KEY,        
    TENNV NVARCHAR(100),
    SDT VARCHAR(15),
    GIOITINH NVARCHAR(10), 
    NGAYSINH DATE,
    EMAIL VARCHAR(100) NOT NULL UNIQUE,
    DIACHI NVARCHAR(200)
);

CREATE TABLE PHONG (
    MAP CHAR(5) PRIMARY KEY,
    TENPHONG NVARCHAR(100),
    LOAIPHONG NVARCHAR(50),
    DOULUUTEN BIT
);

CREATE TABLE DONGTHIETBI (
    MADONGTB CHAR(5) PRIMARY KEY,
    TENDONGTB NVARCHAR(100),
    HINHANH NVARCHAR(200),
    SOLUONG INT,
    MOTA NVARCHAR(MAX)
);

CREATE TABLE THIETBI (
    MATB CHAR(5) PRIMARY KEY,
    SERI VARCHAR(50),
    MAP CHAR(5),
    MADONGTB CHAR(5),
    TRANGTHAI NVARCHAR(50),
    NGAYNHAP DATE,
    FOREIGN KEY (MAP) REFERENCES PHONG(MAP),
    FOREIGN KEY (MADONGTB) REFERENCES DONGTHIETBI(MADONGTB)
);

CREATE TABLE TAIKHOAN (
    TENDANGNHAP VARCHAR(20) PRIMARY KEY,  
    MATKHAU VARCHAR(100) NOT NULL,
    LOAITK INT NOT NULL,                  
    MASV CHAR(8) NULL,
    MANV CHAR(8) NULL,

    CONSTRAINT CHK_TAIKHOAN CHECK (
        (MASV IS NOT NULL AND MANV IS NULL)
        OR
        (MASV IS NULL AND MANV IS NOT NULL)
    ),

    FOREIGN KEY (MASV) REFERENCES SINHVIEN(MASV),
    FOREIGN KEY (MANV) REFERENCES NHANVIEN(MANV)
);

CREATE TABLE PHIEUMUON (
    MAPM CHAR(5) PRIMARY KEY,
    NGAYMUON DATE,
    NGAYLAP DATETIME,
    MANV CHAR(8),
    MASV CHAR(8),
    TRANGTHAI NVARCHAR(50),
    LYDOMUON NVARCHAR(200),
    LYDOTUCHOI NVARCHAR(200),
    LYDOHUY NVARCHAR(200),
    FOREIGN KEY (MANV) REFERENCES NHANVIEN(MANV),
    FOREIGN KEY (MASV) REFERENCES SINHVIEN(MASV)
);

CREATE TABLE CHITIETPHIEUMUON (
    MAPM CHAR(5),
    MATB CHAR(5),
    NGAYTRA DATE,
    PRIMARY KEY (MAPM, MATB),
    FOREIGN KEY (MAPM) REFERENCES PHIEUMUON(MAPM),
    FOREIGN KEY (MATB) REFERENCES THIETBI(MATB)
);

CREATE TABLE PHIEUSUA (
    MAPS CHAR(5) PRIMARY KEY,
    NGAYLAP DATETIME,
    NGAYSUA DATE,
    TONGCHIPHI DECIMAL(18,2)
);

CREATE TABLE CHITIETPHIEUSUA (
    MAPS CHAR(5),
    MATB CHAR(5),
    NGAYNHANTHUANH DATE,
    MOTA NVARCHAR(200),
    CHIPHI DECIMAL(18,2),
    PRIMARY KEY (MAPS, MATB),
    FOREIGN KEY (MAPS) REFERENCES PHIEUSUA(MAPS),
    FOREIGN KEY (MATB) REFERENCES THIETBI(MATB)
);
GO

INSERT INTO KHOA (MAKHOA, TENKHOA) VALUES
('K001', N'Công nghệ thông tin'),
('K002', N'Kinh tế'),
('K003', N'Du lịch'),
('K004', N'Kỹ thuật'),
('K005', N'Quản trị kinh doanh'),
('K006', N'Ngôn ngữ Anh'),
('K007', N'Hải Dương Học'),
('K008', N'Điện – Điện tử'),
('K009', N'Cơ khí'),
('K010', N'Nuôi trồng thủy sản');

INSERT INTO NGANH (MANGANH, TENNGANH) VALUES
('N001', N'Công nghệ thông tin'),
('N002', N'Kế toán'),
('N003', N'Quản trị kinh doanh'),
('N004', N'Điện tử viễn thông'),
('N005', N'Ngôn ngữ Anh'),
('N006', N'Du lịch'),
('N007', N'Hải Dương học'),
('N008', N'Kỹ thuật cơ khí'),
('N009', N'Điện – Điện tử'),
('N010', N'Nuôi trồng thủy sản');

INSERT INTO SINHVIEN (MASV, TENSV, SDT, NGAYSINH, GIOITINH, EMAIL, DIACHI, MAKHOA, MANGANH) VALUES
('64000001', N'Nguyễn Văn An', '0945123456', '2004-03-12', N'Nam', 'nguyenvanan.64cntt@ntu.edu.vn', N'98 Nguyễn Đình Chiểu, Vĩnh Thọ', 'K001', 'N001'),
('64000002', N'Trần Thị Minh Ngọc', '0938123123', '2004-08-22', N'Nữ', 'tranthiminhngoc.64cntt@ntu.edu.vn', N'102 Nguyễn Đình Chiểu, Vĩnh Thọ', 'K001', 'N001'),
('64000003', N'Lê Quang Huy', '0905672345', '2003-11-02', N'Nam', 'lequanghuy.64ketoan@ntu.edu.vn', N'45 Hai Tháng Tư, Vĩnh Thọ', 'K002', 'N002'),
('65000004', N'Phạm Thị Thu Hà', '0918234455', '2004-01-18', N'Nữ', 'phamthithuha.65cntt@ntu.edu.vn', N'12 Trần Quý Cáp, Vĩnh Thọ', 'K001', 'N001'),
('66000005', N'Võ Nhật Nam', '0987765544', '2004-04-05', N'Nam', 'vonhatnam.66cokhi@ntu.edu.vn', N'78 Lê Hồng Phong, Nha Trang', 'K004', 'N008'),
('64000006', N'Nguyễn Thị Thanh Trúc', '0945654321', '2004-06-13', N'Nữ', 'nguyenthithanhtruc.64cntt@ntu.edu.vn', N'23 Nguyễn Khuyến, Vĩnh Hải', 'K001', 'N001'),
('64000007', N'Đặng Minh Khang', '0909988776', '2003-12-25', N'Nam', 'dangminhkhang.64cntt@ntu.edu.vn', N'56 Phạm Văn Đồng, Vĩnh Hải', 'K001', 'N001'),
('66000008', N'Huỳnh Mai Phương', '0935221100', '2004-05-20', N'Nữ', 'huynhmaiphuong.66qtkd@ntu.edu.vn', N'14 Bạch Đằng, Nha Trang', 'K002', 'N003'),
('65000009', N'Lý Quốc Khánh', '0912349987', '2004-02-17', N'Nam', 'lyquockhanh.65cntt@ntu.edu.vn', N'67 Nguyễn Trãi, Vĩnh Thọ', 'K001', 'N001'),
('64000010', N'Trương Mỹ Tiên', '0923456678', '2004-09-09', N'Nữ', 'truongmytien.64ketoan@ntu.edu.vn', N'32 Ngô Gia Tự, Nha Trang', 'K002', 'N002'),
('64000011', N'Phạm Văn Lực', '0945987234', '2004-10-21', N'Nam', 'phamvanluc.64cntt@ntu.edu.vn', N'11 Nguyễn Chánh, Vĩnh Phước', 'K001', 'N001'),
('66000012', N'Đỗ Thị Ánh Dương', '0901223344', '2004-12-01', N'Nữ', 'dothianhduong.66qtkd@ntu.edu.vn', N'37 Trần Bình Trọng, Nha Trang', 'K002', 'N003'),
('64000013', N'Vũ Tuấn Kiệt', '0933445567', '2004-07-12', N'Nam', 'vutuankiet.64cntt@ntu.edu.vn', N'89 Lê Thánh Tôn, Vĩnh Thọ', 'K001', 'N001'),
('67000014', N'Ngô Mỹ Hạnh', '0977123445', '2004-11-14', N'Nữ', 'ngomyhanh.67cntt@ntu.edu.vn', N'102 Trần Phú, Nha Trang', 'K001', 'N001'),
('65000015', N'Hồ Gia Bảo', '0923456677', '2004-03-28', N'Nam', 'hogiabao.65cokhi@ntu.edu.vn', N'65 Hoàng Hoa Thám, Nha Trang', 'K004', 'N008'),
('64000016', N'Nguyễn Hoài Thu', '0981122335', '2004-06-10', N'Nữ', 'nguyenhoaithu.64cntt@ntu.edu.vn', N'21 Lý Nam Đế, Vĩnh Thọ', 'K001', 'N001'),
('66000017', N'Trần Minh Tâm', '0934556678', '2004-01-30', N'Nam', 'tranminhtam.66cntt@ntu.edu.vn', N'47 Lý Thường Kiệt, Nha Trang', 'K001', 'N001'),
('65000018', N'Bùi Thanh Mai', '0945332211', '2004-02-16', N'Nữ', 'buithanhmai.65qtkd@ntu.edu.vn', N'33 Pasteur, Vĩnh Hải', 'K002', 'N003'),
('64000019', N'Đặng Tuấn Anh', '0908877665', '2004-08-03', N'Nam', 'dangtuananh.64cntt@ntu.edu.vn', N'79 Thái Nguyên, Nha Trang', 'K001', 'N001'),
('66000020', N'Phan Thị Yến', '0922334455', '2004-04-09', N'Nữ', 'phanthiyen.66cntt@ntu.edu.vn', N'28 Nguyễn Thiện Thuật, Nha Trang', 'K001', 'N001'),
('64000021', N'Hoàng Minh Nhật', '0938664422', '2004-03-02', N'Nam', 'hoangminhnhat.64cntt@ntu.edu.vn', N'27 Sinh Trung, Nha Trang', 'K001', 'N001'),
('65000022', N'Tô Phương Thảo', '0912456732', '2004-10-07', N'Nữ', 'tophuongthao.65cntt@ntu.edu.vn', N'17 Đoàn Trần Nghiệp, Vĩnh Phước', 'K001', 'N001'),
('64000023', N'Đinh Quốc Việt', '0977334411', '2004-09-23', N'Nam', 'dinhquocviet.64cntt@ntu.edu.vn', N'45 Nguyễn Văn Cừ, Nha Trang', 'K001', 'N001'),
('65000024', N'Nguyễn Thị Khánh Vy', '0944567889', '2004-12-19', N'Nữ', 'nguyenthikhanhvy.65cntt@ntu.edu.vn', N'12 Nguyễn Đình Chiểu, Vĩnh Thọ', 'K001', 'N001'),
('64000025', N'Lâm Quốc Hùng', '0935887991', '2004-03-11', N'Nam', 'lamquochung.64cokhi@ntu.edu.vn', N'5 Trần Nguyên Hãn, Nha Trang', 'K004', 'N008'),
('66000026', N'Hà Thị Bích Trâm', '0906677882', '2004-08-18', N'Nữ', 'hathibichtram.66qtkd@ntu.edu.vn', N'82 Bạch Đằng, Nha Trang', 'K002', 'N003'),
('67000027', N'Nguyễn Tuấn Kiệt', '0917788990', '2004-05-26', N'Nam', 'nguyentuankiet.67cntt@ntu.edu.vn', N'19 Lê Đại Hành, Vĩnh Thọ', 'K001', 'N001'),
('64000028', N'Trịnh Ngọc Mai', '0947123344', '2004-11-11', N'Nữ', 'trinhngocmai.64cntt@ntu.edu.vn', N'58 Quang Trung, Nha Trang', 'K001', 'N001'),
('64000029', N'Lương Hoài Nam', '0934456672', '2004-07-20', N'Nam', 'luonghoainam.64ketoan@ntu.edu.vn', N'32 Yersin, Nha Trang', 'K002', 'N002'),
('64000030', N'Phan Ngọc Ánh', '0905337766', '2004-06-30', N'Nữ', 'phanngocanh.64cntt@ntu.edu.vn', N'100 Tháp Bà, Vĩnh Thọ', 'K001', 'N001');

INSERT INTO NHANVIEN (MANV, TENNV, SDT, GIOITINH, NGAYSINH, EMAIL, DIACHI) VALUES
('12345678', N'Nguyễn Văn An', '0905000001', N'Nam', '1990-01-10', 'an.nv01@dhnt.edu.vn', N'02 Đường 2/4, Vĩnh Thọ'),
('87654321', N'Trần Thị Bình', '0905000002', N'Nữ', '1991-02-11', 'binh.tt02@dhnt.edu.vn', N'Trần Phú, Nha Trang'),
('11223344', N'Lê Quốc Cường', '0905000003', N'Nam', '1988-03-22', 'cuong.lq03@dhnt.edu.vn', N'Vĩnh Hải, Nha Trang'),
('44332211', N'Phạm Minh Đức', '0905000004', N'Nam', '1992-04-14', 'duc.pm04@dhnt.edu.vn', N'Hòn Chồng'),
('99887766', N'Đỗ Thanh Hà', '0905000005', N'Nữ', '1989-05-15', 'ha.dt05@dhnt.edu.vn', N'Lê Duẩn'),
('66778899', N'Huỳnh Ngọc Tín', '0905000006', N'Nam', '1990-06-16', 'tin.hn06@dhnt.edu.vn', N'Nguyễn Khuyến'),
('13579246', N'Võ Quang Nhật', '0905000007', N'Nam', '1987-07-17', 'nhat.vq07@dhnt.edu.vn', N'Pasteur'),
('24681357', N'Đặng Thu Hà', '0905000008', N'Nữ', '1991-08-18', 'ha.dt08@dhnt.edu.vn', N'Lộc Thọ'),
('55551111', N'Phan Tấn Lộc', '0905000009', N'Nam', '1986-09-19', 'loc.pt09@dhnt.edu.vn', N'Phước Hải'),
('77772222', N'Trần Kim Yến', '0905000010', N'Nữ', '1993-10-20', 'yen.tk10@dhnt.edu.vn', N'Hùng Vương');

INSERT INTO PHONG (MAP, TENPHONG, LOAIPHONG, DOULUUTEN) VALUES
('P0001', N'Phòng Máy 1', N'Phòng máy', 1),
('P0002', N'Phòng Máy 2', N'Phòng máy', 1),
('P0003', N'Phòng Thí Nghiệm', N'Thí nghiệm', 0),
('P0004', N'Phòng Điện - Điện tử', N'Điện tử', 0),
('P0005', N'Phòng Thực hành', N'Thực hành', 1);

INSERT INTO DONGTHIETBI (MADONGTB, TENDONGTB, HINHANH, SOLUONG, MOTA) VALUES
('DTB01', N'Máy tính để bàn', NULL, 50, N'Các PC cố định.'),
('DTB02', N'Máy in', NULL, 15, N'Máy in laser và phun màu.'),
('DTB03', N'Máy chiếu', NULL, 20, N'Thiết bị trình chiếu.'),
('DTB04', N'Máy ảnh', NULL, 10, N'Máy ảnh DSLR và Mirrorless.'),
('DTB05', N'Máy tính xách tay', NULL, 30, N'Laptop phục vụ học tập và nghiên cứu.');

INSERT INTO THIETBI (MATB, SERI, MAP, MADONGTB, TRANGTHAI, NGAYNHAP) VALUES
('L001', 'SNLAP0101', 'P0001', 'DTB05', N'Sẵn sàng', '2023-01-01'),
('L002', 'SNLAP0102', 'P0001', 'DTB05', N'Đang mượn', '2023-01-01'),
('L003', 'SNLAP0103', 'P0001', 'DTB05', N'Hỏng', '2023-01-01'),
('L004', 'SNLAP0104', 'P0001', 'DTB05', N'Sẵn sàng', '2023-01-01'),
('L005', 'SNLAP0105', 'P0001', 'DTB05', N'Sẵn sàng', '2023-01-01'),
('L006', 'SNLAP0106', 'P0001', 'DTB05', N'Đang mượn', '2023-02-10'),
('L007', 'SNLAP0107', 'P0001', 'DTB05', N'Sẵn sàng', '2023-02-10'),
('L008', 'SNLAP0108', 'P0001', 'DTB05', N'Sẵn sàng', '2023-02-10'),
('L009', 'SNLAP0109', 'P0001', 'DTB05', N'Sẵn sàng', '2023-02-10'),
('L010', 'SNLAP0110', 'P0001', 'DTB05', N'Đang mượn', '2023-02-10'),
('P001', 'SNPC0201', 'P0002', 'DTB01', N'Sẵn sàng', '2022-11-15'),
('P002', 'SNPC0202', 'P0002', 'DTB01', N'Sẵn sàng', '2022-11-15'),
('P003', 'SNPC0203', 'P0002', 'DTB01', N'Sẵn sàng', '2022-11-15'),
('P004', 'SNPC0204', 'P0002', 'DTB01', N'Sẵn sàng', '2022-11-15'),
('P005', 'SNPC0205', 'P0002', 'DTB01', N'Sẵn sàng', '2022-11-15'),
('R001', 'SNPRO0301', 'P0003', 'DTB03', N'Sẵn sàng', '2023-05-20'),
('R002', 'SNPRO0302', 'P0003', 'DTB03', N'Đang mượn', '2023-05-20'),
('C001', 'SNCAM0401', 'P0004', 'DTB04', N'Sẵn sàng', '2023-08-01'),
('C002', 'SNCAM0402', 'P0004', 'DTB04', N'Đang mượn', '2023-08-01'),
('K001', 'SNKEY0501', 'P0001', 'DTB01', N'Sẵn sàng', '2024-03-10'),
('K002', 'SNKEY0502', 'P0001', 'DTB01', N'Sẵn sàng', '2024-03-10'),
('L011', 'SNLAP0111', 'P0001', 'DTB05', N'Sẵn sàng', '2023-03-15'),
('L012', 'SNLAP0112', 'P0001', 'DTB05', N'Sẵn sàng', '2023-03-15'),
('L013', 'SNLAP0113', 'P0001', 'DTB05', N'Đang mượn', '2023-03-15'),
('L014', 'SNLAP0114', 'P0001', 'DTB05', N'Sẵn sàng', '2023-03-15'),
('L015', 'SNLAP0115', 'P0001', 'DTB05', N'Sẵn sàng', '2023-03-15'),
('L016', 'SNLAP0116', 'P0001', 'DTB05', N'Sẵn sàng', '2023-04-20'),
('L017', 'SNLAP0117', 'P0001', 'DTB05', N'Sẵn sàng', '2023-04-20'),
('L018', 'SNLAP0118', 'P0001', 'DTB05', N'Sẵn sàng', '2023-04-20'),
('L019', 'SNLAP0119', 'P0001', 'DTB05', N'Sẵn sàng', '2023-04-20'),
('L020', 'SNLAP0120', 'P0001', 'DTB05', N'Đang mượn', '2023-04-20'),
('P006', 'SNPC0206', 'P0002', 'DTB01', N'Sẵn sàng', '2022-11-15'),
('P007', 'SNPC0207', 'P0002', 'DTB01', N'Sẵn sàng', '2022-11-15'),
('P008', 'SNPC0208', 'P0002', 'DTB01', N'Sẵn sàng', '2022-11-15'),
('P009', 'SNPC0209', 'P0002', 'DTB01', N'Sẵn sàng', '2022-11-15'),
('P010', 'SNPC0210', 'P0002', 'DTB01', N'Sẵn sàng', '2022-11-15'),
('R003', 'SNPRO0303', 'P0003', 'DTB03', N'Sẵn sàng', '2023-05-20'),
('R004', 'SNPRO0304', 'P0003', 'DTB03', N'Sẵn sàng', '2023-05-20'),
('C003', 'SNCAM0403', 'P0004', 'DTB04', N'Sẵn sàng', '2023-08-01'),
('K003', 'SNKEY0503', 'P0001', 'DTB01', N'Sẵn sàng', '2024-03-10'),
('K004', 'SNKEY0504', 'P0001', 'DTB01', N'Sẵn sàng', '2024-03-10');

INSERT INTO PHIEUMUON (MAPM, NGAYMUON, NGAYLAP, MANV, MASV, TRANGTHAI, LYDOMUON, LYDOTUCHOI, LYDOHUY) VALUES
('PM001', '2024-01-10', '2024-01-09 08:00', '12345678', '64000001', N'Đang mượn', N'Mượn máy học lập trình', NULL, NULL),
('PM002', '2024-01-11', '2024-01-10 09:00', '87654321', '64000002', N'Chờ duyệt', N'Học Python', NULL, NULL),
('PM003', '2024-01-12', '2024-01-11 10:00', '11223344', '64000003', N'Đã trả', N'Thực hành Java', NULL, NULL),
('PM004', '2024-01-13', '2024-01-12 11:00', '44332211', '65000004', N'Đang mượn', N'Học SQL', NULL, NULL),
('PM005', '2024-01-14', '2024-01-13 13:00', '99887766', '66000005', N'Đã trả', N'Học C#', NULL, NULL),
('PM006', '2024-01-15', '2024-01-14 09:00', '66778899', '64000006', N'Chờ duyệt', N'Học mạng máy tính', NULL, NULL),
('PM007', '2024-01-16', '2024-01-15 08:00', '13579246', '64000007', N'Đang mượn', N'Học AI căn bản', NULL, NULL),
('PM008', '2024-01-17', '2024-01-16 10:30', '24681357', '66000008', N'Đã trả', N'Làm đồ án', NULL, NULL),
('PM009', '2024-01-18', '2024-01-17 07:50', '55551111', '65000009', N'Chờ duyệt', N'Học Python nâng cao', NULL, NULL),
('PM010', '2024-01-19', '2024-01-18 09:10', '77772222', '64000010', N'Đang mượn', N'Học AI', NULL, NULL),
('PM011', '2024-01-20', '2024-01-19 14:00', '12345678', '64000011', N'Đã trả', N'Học Web', NULL, NULL),
('PM012', '2024-01-21', '2024-01-20 15:00', '87654321', '66000012', N'Chờ duyệt', N'Hoàn thiện báo cáo', NULL, NULL),
('PM013', '2024-01-22', '2024-01-21 16:00', '11223344', '64000013', N'Đang mượn', N'Lập trình mobile', NULL, NULL),
('PM014', '2024-01-23', '2024-01-22 17:00', '44332211', '67000014', N'Đã trả', N'Học IoT', NULL, NULL),
('PM015', '2024-01-24', '2024-01-23 18:00', '99887766', '65000015', N'Chờ duyệt', N'Học HTML', NULL, NULL),
('PM016', '2024-01-25', '2024-01-24 11:00', '66778899', '64000016', N'Đang mượn', N'Học UX/UI', NULL, NULL),
('PM017', '2024-01-26', '2024-01-25 12:00', '13579246', '66000017', N'Chờ duyệt', N'Học mạng', NULL, NULL),
('PM018', '2024-01-27', '2024-01-26 13:00', '24681357', '65000018', N'Đang mượn', N'Học React', NULL, NULL),
('PM019', '2024-01-28', '2024-01-27 10:00', '55551111', '64000019', N'Đã trả', N'Học Arduino', NULL, NULL),
('PM020', '2024-01-29', '2024-01-28 08:00', '77772222', '66000020', N'Chờ duyệt', N'Học mô phỏng', NULL, NULL),
('PM021', '2024-01-30', '2024-01-29 09:00', '12345678', '64000021', N'Đang mượn', N'Làm bài tập lớn', NULL, NULL),
('PM022', '2024-01-31', '2024-01-30 10:00', '87654321', '65000022', N'Đã trả', N'Do đồ án', NULL, NULL),
('PM023', '2024-02-01', '2024-01-31 11:00', '11223344', '64000023', N'Chờ duyệt', N'Học ML', NULL, NULL),
('PM024', '2024-02-02', '2024-02-01 12:00', '44332211', '65000024', N'Chờ duyệt', N'Học tiếng Anh', NULL, NULL),
('PM025', '2024-02-03', '2024-02-02 13:00', '99887766', '64000025', N'Đang mượn', N'Học PowerBI', NULL, NULL),
('PM026', '2024-02-04', '2024-02-03 14:00', '66778899', '66000026', N'Đang mượn', N'Học JavaFX', NULL, NULL),
('PM027', '2024-02-05', '2024-02-04 15:00', '13579246', '67000027', N'Đã trả', N'Học Linux', NULL, NULL),
('PM028', '2024-02-06', '2024-02-05 16:00', '24681357', '64000028', N'Đang mượn', N'Học nodejs', NULL, NULL),
('PM029', '2024-02-07', '2024-02-06 17:00', '55551111', '64000029', N'Chờ duyệt', N'Học Flutter', NULL, NULL),
('PM030', '2024-02-08', '2024-02-07 18:00', '77772222', '64000030', N'Đang mượn', N'Học CSDL', NULL, NULL);

INSERT INTO CHITIETPHIEUMUON (MAPM, MATB, NGAYTRA) VALUES
('PM001', 'L002', NULL),
('PM004', 'C002', NULL),
('PM007', 'L006', NULL),
('PM010', 'L010', NULL),
('PM013', 'L013', NULL),
('PM016', 'L020', NULL),
('PM018', 'P001', NULL),
('PM021', 'P002', NULL),
('PM025', 'R002', NULL),
('PM026', 'C001', NULL),
('PM028', 'P003', NULL),
('PM030', 'P004', NULL),
('PM003', 'L001', '2024-01-12'),
('PM005', 'L004', '2024-01-14'),
('PM008', 'L005', '2024-01-17'),
('PM011', 'L007', '2024-01-20'),
('PM014', 'L008', '2024-01-23'),
('PM019', 'L009', '2024-01-28'),
('PM022', 'L011', '2024-01-31'),
('PM027', 'L012', '2024-02-05');

INSERT INTO PHIEUSUA (MAPS, NGAYLAP, NGAYSUA, TONGCHIPHI) VALUES
('PS001', '2025-11-04 10:00:00', '2025-11-15', 850000.00), 
('PS002', '2025-11-13 15:30:00', NULL, 0.00),
('PS003', '2025-11-20 09:00:00', '2025-11-25', 400000.00), 
('PS004', '2025-11-26 11:00:00', NULL, 0.00), 
('PS005', '2025-11-26 12:30:00', NULL, 0.00);

INSERT INTO CHITIETPHIEUSUA (MAPS, MATB, NGAYNHANTHUANH, MOTA, CHIPHI) VALUES
('PS001', 'L003', '2025-11-04', N'Thay màn hình LCD 15.6 inch.', 850000.00),
('PS002', 'P005', '2025-11-13', N'Cài đặt lại hệ điều hành, cấu hình phần mềm.', 0.00),
('PS003', 'P006', '2025-11-20', N'Thay thế chuột và bàn phím Logitech.', 400000.00),
('PS004', 'L007', '2025-11-26', N'Kiểm tra lỗi pin, xác nhận hỏng Cell pin.', 0.00),
('PS005', 'L012', '2025-11-26', N'Báo cáo thiệt hại phần cứng do vỡ góc vỏ máy.', 0.00);

INSERT INTO TAIKHOAN (TENDANGNHAP, MATKHAU, LOAITK, MASV, MANV) 
SELECT 
    NV.MANV AS TENDANGNHAP, 
    CASE 
        WHEN NV.MANV = '12345678' THEN 'admin123' 
        ELSE '123456' 
    END AS MATKHAU,
    CASE 
        WHEN NV.MANV = '12345678' THEN 1  
        ELSE 2   
    END AS LOAITK,
    NULL AS MASV,
    NV.MANV
FROM
    NHANVIEN NV
WHERE
    NV.MANV IN (
        '12345678', '87654321', '11223344', '44332211', '99887766',
        '66778899', '13579246', '24681357', '55551111', '77772222'
    );

INSERT INTO TAIKHOAN (TENDANGNHAP, MATKHAU, LOAITK, MASV, MANV) 
SELECT 
    SV.MASV AS TENDANGNHAP, 
    'sv' + RIGHT(SV.MASV, 2) AS MATKHAU, 
    3 AS LOAITK, 
    SV.MASV AS MASV,
    NULL AS MANV
FROM
    SINHVIEN SV
WHERE
    SV.MASV IN (
        '64000001', '64000002', '64000003', '65000004', '66000005', '64000006', '64000007', '66000008', '65000009', '64000010',
        '64000011', '66000012', '64000013', '67000014', '65000015', '64000016', '66000017', '65000018', '64000019', '66000020',
        '64000021', '65000022', '64000023', '65000024', '64000025', '66000026', '67000027', '64000028', '64000029', '64000030'
    );
GO




