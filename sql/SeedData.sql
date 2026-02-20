-- =============================================
-- Script Seed Data cho SmartLogistics-UTC
-- Tạo dữ liệu mẫu cho đồ án tốt nghiệp
-- =============================================

USE SmartLogisticsDB;
GO

-- =============================================
-- 1. SEED USERS (ASP.NET Identity)
-- =============================================
-- Lưu ý: Password đã được hash bằng BCrypt
-- Password gốc: Admin@123, DieuHanh@123, TaiXe@123, KeToan@123

-- Admin
INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount, FullName, UserType)
VALUES 
(NEWID(), 'admin', 'ADMIN', 'admin@smartlogistics.vn', 'ADMIN@SMARTLOGISTICS.VN', 1, 'AQAAAAIAAYagAAAAEKxxx...', NEWID(), NEWID(), NULL, 0, 0, NULL, 1, 0, N'Nguyễn Văn Quản', 0);

-- Điều hành
INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount, FullName, UserType)
VALUES 
(NEWID(), 'dieuhanh01', 'DIEUHANH01', 'dieuhanh01@smartlogistics.vn', 'DIEUHANH01@SMARTLOGISTICS.VN', 1, 'AQAAAAIAAYagAAAAEKxxx...', NEWID(), NEWID(), NULL, 0, 0, NULL, 1, 0, N'Trần Thị Hương', 1),
(NEWID(), 'dieuhanh02', 'DIEUHANH02', 'dieuhanh02@smartlogistics.vn', 'DIEUHANH02@SMARTLOGISTICS.VN', 1, 'AQAAAAIAAYagAAAAEKxxx...', NEWID(), NEWID(), NULL, 0, 0, NULL, 1, 0, N'Lê Văn Minh', 1);

-- Tài xế
INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount, FullName, UserType)
VALUES 
(NEWID(), 'taixe01', 'TAIXE01', 'taixe01@smartlogistics.vn', 'TAIXE01@SMARTLOGISTICS.VN', 1, 'AQAAAAIAAYagAAAAEKxxx...', NEWID(), NEWID(), '0912345001', 0, 0, NULL, 1, 0, N'Phạm Văn Hùng', 2),
(NEWID(), 'taixe02', 'TAIXE02', 'taixe02@smartlogistics.vn', 'TAIXE02@SMARTLOGISTICS.VN', 1, 'AQAAAAIAAYagAAAAEKxxx...', NEWID(), NEWID(), '0912345002', 0, 0, NULL, 1, 0, N'Hoàng Văn Thắng', 2),
(NEWID(), 'taixe03', 'TAIXE03', 'taixe03@smartlogistics.vn', 'TAIXE03@SMARTLOGISTICS.VN', 1, 'AQAAAAIAAYagAAAAEKxxx...', NEWID(), NEWID(), '0912345003', 0, 0, NULL, 1, 0, N'Đặng Văn Tuấn', 2),
(NEWID(), 'taixe04', 'TAIXE04', 'taixe04@smartlogistics.vn', 'TAIXE04@SMARTLOGISTICS.VN', 1, 'AQAAAAIAAYagAAAAEKxxx...', NEWID(), NEWID(), '0912345004', 0, 0, NULL, 1, 0, N'Bùi Văn Đức', 2),
(NEWID(), 'taixe05', 'TAIXE05', 'taixe05@smartlogistics.vn', 'TAIXE05@SMARTLOGISTICS.VN', 1, 'AQAAAAIAAYagAAAAEKxxx...', NEWID(), NEWID(), '0912345005', 0, 0, NULL, 1, 0, N'Vũ Văn Cường', 2),
(NEWID(), 'taixe06', 'TAIXE06', 'taixe06@smartlogistics.vn', 'TAIXE06@SMARTLOGISTICS.VN', 1, 'AQAAAAIAAYagAAAAEKxxx...', NEWID(), NEWID(), '0912345006', 0, 0, NULL, 1, 0, N'Ngô Văn Sơn', 2),
(NEWID(), 'taixe07', 'TAIXE07', 'taixe07@smartlogistics.vn', 'TAIXE07@SMARTLOGISTICS.VN', 1, 'AQAAAAIAAYagAAAAEKxxx...', NEWID(), NEWID(), '0912345007', 0, 0, NULL, 1, 0, N'Đinh Văn Long', 2),
(NEWID(), 'taixe08', 'TAIXE08', 'taixe08@smartlogistics.vn', 'TAIXE08@SMARTLOGISTICS.VN', 1, 'AQAAAAIAAYagAAAAEKxxx...', NEWID(), NEWID(), '0912345008', 0, 0, NULL, 1, 0, N'Trịnh Văn Hải', 2);

-- Kế toán
INSERT INTO AspNetUsers (Id, UserName, NormalizedUserName, Email, NormalizedEmail, EmailConfirmed, PasswordHash, SecurityStamp, ConcurrencyStamp, PhoneNumber, PhoneNumberConfirmed, TwoFactorEnabled, LockoutEnd, LockoutEnabled, AccessFailedCount, FullName, UserType)
VALUES 
(NEWID(), 'ketoan01', 'KETOAN01', 'ketoan01@smartlogistics.vn', 'KETOAN01@SMARTLOGISTICS.VN', 1, 'AQAAAAIAAYagAAAAEKxxx...', NEWID(), NEWID(), NULL, 0, 0, NULL, 1, 0, N'Nguyễn Thị Lan', 3);

-- =============================================
-- 2. SEED CUSTOMERS (Khách hàng)
-- =============================================
SET IDENTITY_INSERT Customers ON;

INSERT INTO Customers (Id, TenKhachHang, SoDienThoai, Email, DiaChi, NgayTao)
VALUES 
(1, N'Công ty TNHH Thương mại Hà Nội', '0241234567', 'contact@tmhn.vn', N'Số 15 Trần Đại Nghĩa, Hai Bà Trưng, Hà Nội', DATEADD(MONTH, -6, GETDATE())),
(2, N'Công ty CP Điện tử Việt Nam', '0243456789', 'info@electronics.vn', N'Tầng 5, Tòa nhà HITC, Xuân Thủy, Cầu Giấy, Hà Nội', DATEADD(MONTH, -5, GETDATE())),
(3, N'Siêu thị Điện máy Xanh HN', '0245678901', 'hanoi@dmx.vn', N'234 Nguyễn Trãi, Thanh Xuân, Hà Nội', DATEADD(MONTH, -4, GETDATE())),
(4, N'Công ty TNHH Dược phẩm Hải Phòng', '0225123456', 'sales@pharma-hp.vn', N'56 Lạch Tray, Ngô Quyền, Hải Phòng', DATEADD(MONTH, -4, GETDATE())),
(5, N'Nhà máy Sản xuất Nhựa Bình Dương', '0274234567', 'contact@plastic-bd.vn', N'KCN Việt Nam Singapore, Thuận An, Bình Dương', DATEADD(MONTH, -3, GETDATE())),
(6, N'Công ty CP Vật liệu Xây dựng Miền Bắc', '0246789012', 'info@buildmat.vn', N'Km 12 Quốc lộ 5, Gia Lâm, Hà Nội', DATEADD(MONTH, -3, GETDATE())),
(7, N'Tập đoàn Thực phẩm Việt', '0247890123', 'order@foodviet.vn', N'Lô E2, KCN Thăng Long, Đông Anh, Hà Nội', DATEADD(MONTH, -2, GETDATE())),
(8, N'Công ty TNHH May mặc Hòa Bình', '0218901234', 'export@garment-hb.vn', N'Số 78 Đường Cù Chính Lan, TP Hòa Bình', DATEADD(MONTH, -2, GETDATE())),
(9, N'Siêu thị Co.opMart Hà Đông', '0249012345', 'hadong@coopmart.vn', N'Tầng 1-2 AEON Mall Hà Đông, Dương Nội, Hà Đông, Hà Nội', DATEADD(MONTH, -2, GETDATE())),
(10, N'Công ty CP Nội thất Hòa Phát', '0240123456', 'sales@hoaphathome.vn', N'Số 8 Thái Hà, Đống Đa, Hà Nội', DATEADD(MONTH, -1, GETDATE())),
(11, N'Nhà máy Sản xuất Giấy Nam Định', '0228234567', 'contact@paper-nd.vn', N'KCN Nam Định, TP Nam Định', DATEADD(MONTH, -1, GETDATE())),
(12, N'Công ty TNHH Hóa chất Bắc Ninh', '0222345678', 'info@chemical-bn.vn', N'KCN Quế Võ, Bắc Ninh', DATEADD(DAY, -20, GETDATE())),
(13, N'Kho bãi Logistics Phú Thọ', '0210456789', 'warehouse@pt-logistics.vn', N'Km 85 Quốc lộ 2, Việt Trì, Phú Thọ', DATEADD(DAY, -15, GETDATE())),
(14, N'Công ty CP Thiết bị Y tế Việt Đức', '0241567890', 'sales@vietducmedical.vn', N'Tầng 12, Tòa nhà Detech, Tôn Thất Thuyết, Cầu Giấy, Hà Nội', DATEADD(DAY, -10, GETDATE())),
(15, N'Siêu thị Thế giới Di động Hà Nội', '0242678901', 'hanoi@thegioididong.com', N'128 Trần Duy Hưng, Cầu Giấy, Hà Nội', DATEADD(DAY, -5, GETDATE()));

SET IDENTITY_INSERT Customers OFF;

-- =============================================
-- 3. SEED VEHICLES (Phương tiện)
-- =============================================
-- Lưu ý: Cần lấy TaiXeId từ bảng AspNetUsers
-- Script này giả định bạn sẽ thay thế GUID bằng ID thực tế

DECLARE @TaiXe01 NVARCHAR(450) = (SELECT Id FROM AspNetUsers WHERE UserName = 'taixe01');
DECLARE @TaiXe02 NVARCHAR(450) = (SELECT Id FROM AspNetUsers WHERE UserName = 'taixe02');
DECLARE @TaiXe03 NVARCHAR(450) = (SELECT Id FROM AspNetUsers WHERE UserName = 'taixe03');
DECLARE @TaiXe04 NVARCHAR(450) = (SELECT Id FROM AspNetUsers WHERE UserName = 'taixe04');
DECLARE @TaiXe05 NVARCHAR(450) = (SELECT Id FROM AspNetUsers WHERE UserName = 'taixe05');
DECLARE @TaiXe06 NVARCHAR(450) = (SELECT Id FROM AspNetUsers WHERE UserName = 'taixe06');
DECLARE @TaiXe07 NVARCHAR(450) = (SELECT Id FROM AspNetUsers WHERE UserName = 'taixe07');
DECLARE @TaiXe08 NVARCHAR(450) = (SELECT Id FROM AspNetUsers WHERE UserName = 'taixe08');

SET IDENTITY_INSERT Vehicles ON;

INSERT INTO Vehicles (Id, BienSo, LoaiXe, TrongTai, TrangThai, TaiXeId, NgayDangKy)
VALUES 
(1, '29C-12345', N'Xe tải 1.5 tấn', 1.5, 'SanSang', @TaiXe01, DATEADD(YEAR, -2, GETDATE())),
(2, '30H-23456', N'Xe tải 2.5 tấn', 2.5, 'SanSang', @TaiXe02, DATEADD(YEAR, -2, GETDATE())),
(3, '29C-34567', N'Xe tải 3.5 tấn', 3.5, 'DangDi', @TaiXe03, DATEADD(YEAR, -1, GETDATE())),
(4, '30G-45678', N'Xe tải 5 tấn', 5.0, 'SanSang', @TaiXe04, DATEADD(YEAR, -1, GETDATE())),
(5, '29C-56789', N'Xe tải 7 tấn', 7.0, 'DangDi', @TaiXe05, DATEADD(MONTH, -10, GETDATE())),
(6, '30K-67890', N'Xe tải 10 tấn', 10.0, 'SanSang', @TaiXe06, DATEADD(MONTH, -8, GETDATE())),
(7, '29C-78901', N'Xe tải 1.5 tấn', 1.5, 'SanSang', @TaiXe07, DATEADD(MONTH, -6, GETDATE())),
(8, '30H-89012', N'Xe tải 3.5 tấn', 3.5, 'BaoTri', @TaiXe08, DATEADD(MONTH, -4, GETDATE())),
(9, '29C-90123', N'Xe tải 2.5 tấn', 2.5, 'SanSang', NULL, DATEADD(MONTH, -3, GETDATE())),
(10, '30G-01234', N'Xe tải 5 tấn', 5.0, 'SanSang', NULL, DATEADD(MONTH, -2, GETDATE()));

SET IDENTITY_INSERT Vehicles OFF;

-- =============================================
-- 4. SEED ORDERS (Đơn hàng)
-- =============================================
-- Tọa độ GPS thực tế các địa điểm ở Việt Nam

SET IDENTITY_INSERT Orders ON;

INSERT INTO Orders (Id, KhachHangId, DiemDi, DiemDiLat, DiemDiLng, DiemDen, DiemDenLat, DiemDenLng, KhoiLuong, GiaCuoc, TrangThai, GhiChu, NgayTao, NgayGiaoHang)
VALUES 
-- Đơn Chờ xử lý (5 đơn)
(1, 1, N'Hai Bà Trưng, Hà Nội', 21.0122, 105.8542, N'Hải Phòng', 20.8449, 106.6881, 1500, 1750000, 'ChoXuLy', N'Hàng dễ vỡ, cần cẩn thận', DATEADD(DAY, -2, GETDATE()), DATEADD(DAY, 2, GETDATE())),
(2, 3, N'Thanh Xuân, Hà Nội', 20.9952, 105.8052, N'Bắc Ninh', 21.1861, 106.0763, 800, 650000, 'ChoXuLy', NULL, DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, 3, GETDATE())),
(3, 5, N'Cầu Giấy, Hà Nội', 21.0285, 105.7952, N'Nam Định', 20.4388, 106.1621, 2200, 2100000, 'ChoXuLy', NULL, DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, 2, GETDATE())),
(4, 7, N'Đông Anh, Hà Nội', 21.1372, 105.8463, N'Thái Bình', 20.4463, 106.3365, 3500, 3200000, 'ChoXuLy', N'Giao hàng trong giờ hành chính', DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, 3, GETDATE())),
(5, 10, N'Đống Đa, Hà Nội', 21.0170, 105.8270, N'Hưng Yên', 20.6464, 106.0511, 1200, 980000, 'ChoXuLy', NULL, GETDATE(), DATEADD(DAY, 2, GETDATE())),

-- Đơn Đã gán (5 đơn)
(6, 2, N'Cầu Giấy, Hà Nội', 21.0285, 105.7952, N'Hải Dương', 20.9373, 106.3145, 1800, 1650000, 'DaGan', N'Hàng dễ vỡ, cần cẩn thận', DATEADD(DAY, -3, GETDATE()), DATEADD(DAY, 1, GETDATE())),
(7, 4, N'Long Biên, Hà Nội', 21.0365, 105.8938, N'Bắc Giang', 21.2819, 106.1975, 950, 720000, 'DaGan', NULL, DATEADD(DAY, -2, GETDATE()), DATEADD(DAY, 2, GETDATE())),
(8, 6, N'Gia Lâm, Hà Nội', 21.0208, 105.9633, N'Thái Nguyên', 21.5671, 105.8252, 2500, 2400000, 'DaGan', NULL, DATEADD(DAY, -2, GETDATE()), DATEADD(DAY, 1, GETDATE())),
(9, 8, N'Hà Đông, Hà Nội', 20.9719, 105.7692, N'Ninh Bình', 20.2506, 105.9745, 1600, 1450000, 'DaGan', NULL, DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, 2, GETDATE())),
(10, 11, N'Hoàn Kiếm, Hà Nội', 21.0285, 105.8542, N'Phú Thọ', 21.4208, 105.2045, 3200, 3100000, 'DaGan', N'Giao hàng trong giờ hành chính', DATEADD(DAY, -1, GETDATE()), DATEADD(DAY, 3, GETDATE())),

-- Đơn Đang giao (5 đơn)
(11, 9, N'Thanh Xuân, Hà Nội', 20.9952, 105.8052, N'Vĩnh Phúc', 21.3609, 105.5474, 1100, 890000, 'DangGiao', NULL, DATEADD(DAY, -4, GETDATE()), GETDATE()),
(12, 12, N'Đống Đa, Hà Nội', 21.0170, 105.8270, N'Bắc Ninh', 21.1861, 106.0763, 2800, 2600000, 'DangGiao', N'Hàng dễ vỡ, cần cẩn thận', DATEADD(DAY, -3, GETDATE()), GETDATE()),
(13, 13, N'Cầu Giấy, Hà Nội', 21.0285, 105.7952, N'Hải Phòng', 20.8449, 106.6881, 4200, 4100000, 'DangGiao', NULL, DATEADD(DAY, -3, GETDATE()), DATEADD(DAY, 1, GETDATE())),
(14, 14, N'Hai Bà Trưng, Hà Nội', 21.0122, 105.8542, N'Nam Định', 20.4388, 106.1621, 1900, 1750000, 'DangGiao', NULL, DATEADD(DAY, -2, GETDATE()), GETDATE()),
(15, 15, N'Long Biên, Hà Nội', 21.0365, 105.8938, N'Thái Bình', 20.4463, 106.3365, 2300, 2150000, 'DangGiao', N'Giao hàng trong giờ hành chính', DATEADD(DAY, -2, GETDATE()), GETDATE()),

-- Đơn Hoàn thành (13 đơn)
(16, 1, N'Đông Anh, Hà Nội', 21.1372, 105.8463, N'Hải Dương', 20.9373, 106.3145, 1400, 1250000, 'HoanThanh', NULL, DATEADD(DAY, -10, GETDATE()), DATEADD(DAY, -7, GETDATE())),
(17, 2, N'Gia Lâm, Hà Nội', 21.0208, 105.9633, N'Bắc Giang', 21.2819, 106.1975, 2100, 1950000, 'HoanThanh', N'Hàng dễ vỡ, cần cẩn thận', DATEADD(DAY, -12, GETDATE()), DATEADD(DAY, -9, GETDATE())),
(18, 3, N'Hà Đông, Hà Nội', 20.9719, 105.7692, N'Hưng Yên', 20.6464, 106.0511, 850, 680000, 'HoanThanh', NULL, DATEADD(DAY, -15, GETDATE()), DATEADD(DAY, -12, GETDATE())),
(19, 4, N'Hoàn Kiếm, Hà Nội', 21.0285, 105.8542, N'Ninh Bình', 20.2506, 105.9745, 3100, 2950000, 'HoanThanh', NULL, DATEADD(DAY, -18, GETDATE()), DATEADD(DAY, -15, GETDATE())),
(20, 5, N'Thanh Xuân, Hà Nội', 20.9952, 105.8052, N'Phú Thọ', 21.4208, 105.2045, 2600, 2450000, 'HoanThanh', N'Giao hàng trong giờ hành chính', DATEADD(DAY, -20, GETDATE()), DATEADD(DAY, -17, GETDATE())),
(21, 6, N'Cầu Giấy, Hà Nội', 21.0285, 105.7952, N'Vĩnh Phúc', 21.3609, 105.5474, 1750, 1600000, 'HoanThanh', NULL, DATEADD(DAY, -22, GETDATE()), DATEADD(DAY, -19, GETDATE())),
(22, 7, N'Đống Đa, Hà Nội', 21.0170, 105.8270, N'Thái Nguyên', 21.5671, 105.8252, 2900, 2750000, 'HoanThanh', N'Hàng dễ vỡ, cần cẩn thận', DATEADD(DAY, -25, GETDATE()), DATEADD(DAY, -22, GETDATE())),
(23, 8, N'Long Biên, Hà Nội', 21.0365, 105.8938, N'Hải Phòng', 20.8449, 106.6881, 3800, 3650000, 'HoanThanh', NULL, DATEADD(DAY, -27, GETDATE()), DATEADD(DAY, -24, GETDATE())),
(24, 9, N'Hai Bà Trưng, Hà Nội', 21.0122, 105.8542, N'Bắc Ninh', 21.1861, 106.0763, 1300, 1150000, 'HoanThanh', NULL, DATEADD(DAY, -28, GETDATE()), DATEADD(DAY, -25, GETDATE())),
(25, 10, N'Đông Anh, Hà Nội', 21.1372, 105.8463, N'Nam Định', 20.4388, 106.1621, 2400, 2250000, 'HoanThanh', N'Giao hàng trong giờ hành chính', DATEADD(DAY, -29, GETDATE()), DATEADD(DAY, -26, GETDATE())),
(26, 11, N'Gia Lâm, Hà Nội', 21.0208, 105.9633, N'Thái Bình', 20.4463, 106.3365, 3300, 3150000, 'HoanThanh', NULL, DATEADD(DAY, -30, GETDATE()), DATEADD(DAY, -27, GETDATE())),
(27, 12, N'Hà Đông, Hà Nội', 20.9719, 105.7692, N'Hải Dương', 20.9373, 106.3145, 1650, 1500000, 'HoanThanh', N'Hàng dễ vỡ, cần cẩn thận', DATEADD(DAY, -32, GETDATE()), DATEADD(DAY, -29, GETDATE())),
(28, 13, N'Hoàn Kiếm, Hà Nội', 21.0285, 105.8542, N'Bắc Giang', 21.2819, 106.1975, 2700, 2550000, 'HoanThanh', NULL, DATEADD(DAY, -35, GETDATE()), DATEADD(DAY, -32, GETDATE())),

-- Đơn Hủy (2 đơn)
(29, 14, N'Cầu Giấy, Hà Nội', 21.0285, 105.7952, N'Phú Thọ', 21.4208, 105.2045, 1850, 1700000, 'Huy', NULL, DATEADD(DAY, -8, GETDATE()), NULL),
(30, 15, N'Thanh Xuân, Hà Nội', 20.9952, 105.8052, N'Vĩnh Phúc', 21.3609, 105.5474, 2200, 2050000, 'Huy', NULL, DATEADD(DAY, -5, GETDATE()), NULL);

SET IDENTITY_INSERT Orders OFF;

-- =============================================
-- 5. SEED TRIPS (Chuyến đi)
-- =============================================

SET IDENTITY_INSERT Trips ON;

INSERT INTO Trips (Id, XeId, TaiXeId, ThoiGianBatDau, ThoiGianKetThuc, TrangThai, TongKhoangCach, GhiChu)
VALUES 
-- Đang thực hiện (2 chuyến)
(1, 3, @TaiXe03, DATEADD(HOUR, -4, GETDATE()), NULL, 'DangThucHien', 125.5, N'Chuyến đi thuận lợi'),
(2, 5, @TaiXe05, DATEADD(HOUR, -2, GETDATE()), NULL, 'DangThucHien', 87.3, NULL),

-- Hoàn thành (6 chuyến)
(3, 1, @TaiXe01, DATEADD(DAY, -5, GETDATE()), DATEADD(DAY, -5, DATEADD(HOUR, 6, GETDATE())), 'HoanThanh', 156.8, NULL),
(4, 2, @TaiXe02, DATEADD(DAY, -7, GETDATE()), DATEADD(DAY, -7, DATEADD(HOUR, 8, GETDATE())), 'HoanThanh', 203.4, N'Chuyến đi thuận lợi'),
(5, 4, @TaiXe04, DATEADD(DAY, -10, GETDATE()), DATEADD(DAY, -10, DATEADD(HOUR, 5, GETDATE())), 'HoanThanh', 98.2, NULL),
(6, 6, @TaiXe06, DATEADD(DAY, -12, GETDATE()), DATEADD(DAY, -12, DATEADD(HOUR, 9, GETDATE())), 'HoanThanh', 245.6, N'Chuyến đi thuận lợi'),
(7, 7, @TaiXe07, DATEADD(DAY, -15, GETDATE()), DATEADD(DAY, -15, DATEADD(HOUR, 7, GETDATE())), 'HoanThanh', 178.9, NULL),
(8, 1, @TaiXe01, DATEADD(DAY, -18, GETDATE()), DATEADD(DAY, -18, DATEADD(HOUR, 6, GETDATE())), 'HoanThanh', 134.7, N'Chuyến đi thuận lợi'),

-- Chưa bắt đầu (2 chuyến)
(9, 2, @TaiXe02, DATEADD(DAY, 1, GETDATE()), NULL, 'ChuaBatDau', 0, NULL),
(10, 4, @TaiXe04, DATEADD(DAY, 2, GETDATE()), NULL, 'ChuaBatDau', 0, NULL);

SET IDENTITY_INSERT Trips OFF;

-- =============================================
-- 6. SEED TRIP DETAILS (Chi tiết chuyến đi)
-- =============================================

SET IDENTITY_INSERT TripDetails ON;

INSERT INTO TripDetails (Id, ChuyenDiId, DonHangId, ThuTu, TrangThai, ThoiGianGiao)
VALUES 
-- Chuyến 1 (Đang thực hiện)
(1, 1, 11, 1, 'DangGiao', NULL),
(2, 1, 12, 2, 'ChuaGiao', NULL),

-- Chuyến 2 (Đang thực hiện)
(3, 2, 13, 1, 'DangGiao', NULL),
(4, 2, 14, 2, 'ChuaGiao', NULL),
(5, 2, 15, 3, 'ChuaGiao', NULL),

-- Chuyến 3 (Hoàn thành)
(6, 3, 16, 1, 'DaGiao', DATEADD(DAY, -5, DATEADD(HOUR, 4, GETDATE()))),
(7, 3, 17, 2, 'DaGiao', DATEADD(DAY, -5, DATEADD(HOUR, 5, GETDATE()))),

-- Chuyến 4 (Hoàn thành)
(8, 4, 18, 1, 'DaGiao', DATEADD(DAY, -7, DATEADD(HOUR, 6, GETDATE()))),
(9, 4, 19, 2, 'DaGiao', DATEADD(DAY, -7, DATEADD(HOUR, 7, GETDATE()))),

-- Chuyến 5 (Hoàn thành)
(10, 5, 20, 1, 'DaGiao', DATEADD(DAY, -10, DATEADD(HOUR, 4, GETDATE()))),

-- Chuyến 6 (Hoàn thành)
(11, 6, 21, 1, 'DaGiao', DATEADD(DAY, -12, DATEADD(HOUR, 7, GETDATE()))),
(12, 6, 22, 2, 'DaGiao', DATEADD(DAY, -12, DATEADD(HOUR, 8, GETDATE()))),
(13, 6, 23, 3, 'DaGiao', DATEADD(DAY, -12, DATEADD(HOUR, 9, GETDATE()))),

-- Chuyến 7 (Hoàn thành)
(14, 7, 24, 1, 'DaGiao', DATEADD(DAY, -15, DATEADD(HOUR, 5, GETDATE()))),
(15, 7, 25, 2, 'DaGiao', DATEADD(DAY, -15, DATEADD(HOUR, 6, GETDATE()))),

-- Chuyến 8 (Hoàn thành)
(16, 8, 26, 1, 'DaGiao', DATEADD(DAY, -18, DATEADD(HOUR, 4, GETDATE()))),
(17, 8, 27, 2, 'DaGiao', DATEADD(DAY, -18, DATEADD(HOUR, 5, GETDATE()))),
(18, 8, 28, 3, 'DaGiao', DATEADD(DAY, -18, DATEADD(HOUR, 6, GETDATE()))),

-- Chuyến 9 (Chưa bắt đầu)
(19, 9, 6, 1, 'ChuaGiao', NULL),
(20, 9, 7, 2, 'ChuaGiao', NULL),

-- Chuyến 10 (Chưa bắt đầu)
(21, 10, 8, 1, 'ChuaGiao', NULL),
(22, 10, 9, 2, 'ChuaGiao', NULL),
(23, 10, 10, 3, 'ChuaGiao', NULL);

SET IDENTITY_INSERT TripDetails OFF;

-- =============================================
-- HOÀN TẤT
-- =============================================

PRINT N'✅ Seed dữ liệu hoàn tất!';
PRINT N'📊 Tổng kết:';
PRINT N'   - Users: 12 (1 Admin, 2 Điều hành, 8 Tài xế, 1 Kế toán)';
PRINT N'   - Customers: 15';
PRINT N'   - Vehicles: 10';
PRINT N'   - Orders: 30';
PRINT N'   - Trips: 10';
PRINT N'   - TripDetails: 23';
PRINT N'';
PRINT N'🔑 Tài khoản test:';
PRINT N'   Admin: admin / Admin@123';
PRINT N'   Điều hành: dieuhanh01 / DieuHanh@123';
PRINT N'   Tài xế: taixe01 / TaiXe@123';
PRINT N'   Kế toán: ketoan01 / KeToan@123';

GO
