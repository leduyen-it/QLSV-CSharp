create database db_QLSV
go

use db_QLSV
go

create table TaiKhoan
(
	Id int identity(1,1) primary key,
	TenDangNhap varchar(255) unique,
	MatKhau varchar(255) not null,
	LoaiTaiKhoan nvarchar(40) default N'Cố vấn học tập'
)
go

create table Khoa
(
	Id int identity(1,1) primary key,
	MaKhoa varchar(255) unique,
	TenKhoa nvarchar(255) not null
)
go

create table Lop
(
	Id int identity(1,1) primary key,
	MaLop varchar(255) unique,
	TenLop nvarchar(255) not null,
	SoLuong int default 0,
	MaKhoa varchar(255) not null,
	foreign key (MaKhoa) references Khoa(MaKhoa)
)
go

create table CoVanHocTap
(
	Id int identity(1,1) primary key,
	MaCVHT varchar(255) unique,
	TenCVHT nvarchar(255) not null,
	NgaySinh Date default GETDATE(),
	GioiTinh nvarchar(4) not null,
	MaKhoa varchar(255) not null,
	MaLop varchar(255) not null,
	foreign key (MaKhoa) references Khoa(MaKhoa),
	foreign key (MaLop) references Lop(MaLop)
)
go

create table MonHoc
(
	Id int identity(1,1) primary key,
	MaMH varchar(255) unique,
	TenMH nvarchar(255) not null,
	SoTC int default 0,
	TietLT int default 0, -- Số tiết lý thuyết
	TietTH int default 0, -- Số tiết thực hành
)
go

create table SinhVien
(
	Id int identity(1,1) primary key,
	MaSV varchar(255) unique,
	TenSV nvarchar(255) not null,
	NgaySinh date default GETDATE(),
	GioiTinh nvarchar(4) not null,
	QueQuan nvarchar(255) not null,
	NgayNhapHoc Date default GETDATE(),
	MaLop varchar(255) not null,
	MaKhoa varchar(255) not null,
	MaCVHT varchar(255) not null,
	foreign key (MaKhoa) references Khoa(MaKhoa),
	foreign key (MaLop) references Lop(MaLop),
	foreign key (MaCVHT) references CoVanHocTap(MaCVHT)
)
go

create table Diem
(
	Id int identity(1,1) primary key,
	MaSV varchar(255) not null,
	MaMH varchar(255) not null,
	PhanTramTrenLop int default 0,
	PhanTramThi int default 0,
	DiemTrenLop float default 0,
	DiemThi float default 0,
	DiemTB float default 0,
	Loai char(1) default'F'
	foreign key(MASV) references SinhVien(MaSV),
	foreign key(MaMH) references MonHoc(MaMH)
)
go
Select *from Diem
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, LoaiTaiKhoan) VALUES ('admin', 'password_hash', N'Quản trị');
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, LoaiTaiKhoan) VALUES ('user1', 'password_hash', N'Người dùng');
SELECT * FROM TaiKhoan;
DELETE FROM TaiKhoan;
-- hoặc DROP TABLE và tạo lại nếu muốn
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, LoaiTaiKhoan) VALUES ('admin', 'password_hash', N'Quản trị');
INSERT INTO TaiKhoan (TenDangNhap, MatKhau, LoaiTaiKhoan) VALUES ('user1', 'password_hash', N'Người dùng');
USE db_QLSV;
GO
SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'Diem';
select *from TaiKhoan;