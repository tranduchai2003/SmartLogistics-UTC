# Tài liệu Dữ liệu Mẫu - SmartLogistics-UTC

## Tổng quan
Hệ thống đã được seed với dữ liệu mẫu chỉnh chu, sát với thực tế vận tải nội địa Việt Nam.

## Thống kê Dữ liệu

| Loại dữ liệu | Số lượng | Mô tả |
|--------------|----------|-------|
| **Users** | 12 | 1 Admin, 2 Điều hành, 8 Tài xế, 1 Kế toán |
| **Customers** | 15 | Công ty, siêu thị, nhà máy thực tế |
| **Vehicles** | 10 | Xe tải từ 1.5 - 10 tấn |
| **Orders** | 30 | Đơn hàng với GPS thực tế |
| **Trips** | 10 | Chuyến đi đã gán xe và tài xế |
| **TripDetails** | ~25 | Chi tiết ghép đơn vào chuyến |

---

## 1. Tài khoản Users

### Admin (1 tài khoản)
| Username | Password | Họ tên | Email |
|----------|----------|--------|-------|
| `admin` | `Admin@123` | Nguyễn Văn Quản | admin@smartlogistics.vn |

### Điều hành (2 tài khoản)
| Username | Password | Họ tên | Email |
|----------|----------|--------|-------|
| `dieuhanh01` | `DieuHanh@123` | Trần Thị Hương | dieuhanh01@smartlogistics.vn |
| `dieuhanh02` | `DieuHanh@123` | Lê Văn Minh | dieuhanh02@smartlogistics.vn |

### Tài xế (8 tài khoản)
| Username | Password | Họ tên | SĐT | Email |
|----------|----------|--------|-----|-------|
| `taixe01` | `TaiXe@123` | Phạm Văn Hùng | 0912345001 | taixe01@smartlogistics.vn |
| `taixe02` | `TaiXe@123` | Hoàng Văn Thắng | 0912345002 | taixe02@smartlogistics.vn |
| `taixe03` | `TaiXe@123` | Đặng Văn Tuấn | 0912345003 | taixe03@smartlogistics.vn |
| `taixe04` | `TaiXe@123` | Bùi Văn Đức | 0912345004 | taixe04@smartlogistics.vn |
| `taixe05` | `TaiXe@123` | Vũ Văn Cường | 0912345005 | taixe05@smartlogistics.vn |
| `taixe06` | `TaiXe@123` | Ngô Văn Sơn | 0912345006 | taixe06@smartlogistics.vn |
| `taixe07` | `TaiXe@123` | Đinh Văn Long | 0912345007 | taixe07@smartlogistics.vn |
| `taixe08` | `TaiXe@123` | Trịnh Văn Hải | 0912345008 | taixe08@smartlogistics.vn |

### Kế toán (1 tài khoản)
| Username | Password | Họ tên | Email |
|----------|----------|--------|-------|
| `ketoan01` | `KeToan@123` | Nguyễn Thị Lan | ketoan01@smartlogistics.vn |

---

## 2. Khách hàng (15 công ty/tổ chức)

1. **Công ty TNHH Thương mại Hà Nội** - 0241234567
2. **Công ty CP Điện tử Việt Nam** - 0243456789
3. **Siêu thị Điện máy Xanh HN** - 0245678901
4. **Công ty TNHH Dược phẩm Hải Phòng** - 0225123456
5. **Nhà máy Sản xuất Nhựa Bình Dương** - 0274234567
6. **Công ty CP Vật liệu Xây dựng Miền Bắc** - 0246789012
7. **Tập đoàn Thực phẩm Việt** - 0247890123
8. **Công ty TNHH May mặc Hòa Bình** - 0218901234
9. **Siêu thị Co.opMart Hà Đông** - 0249012345
10. **Công ty CP Nội thất Hòa Phát** - 0240123456
11. **Nhà máy Sản xuất Giấy Nam Định** - 0228234567
12. **Công ty TNHH Hóa chất Bắc Ninh** - 0222345678
13. **Kho bãi Logistics Phú Thọ** - 0210456789
14. **Công ty CP Thiết bị Y tế Việt Đức** - 0241567890
15. **Siêu thị Thế giới Di động Hà Nội** - 0242678901

---

## 3. Phương tiện (10 xe)

| Biển số | Loại xe | Trọng tải | Tài xế | Trạng thái |
|---------|---------|-----------|--------|------------|
| 29C-12345 | Xe tải 1.5 tấn | 1.5 tấn | Phạm Văn Hùng | Sẵn sàng |
| 30H-23456 | Xe tải 2.5 tấn | 2.5 tấn | Hoàng Văn Thắng | Sẵn sàng |
| 29C-34567 | Xe tải 3.5 tấn | 3.5 tấn | Đặng Văn Tuấn | Đang đi |
| 30G-45678 | Xe tải 5 tấn | 5.0 tấn | Bùi Văn Đức | Sẵn sàng |
| 29C-56789 | Xe tải 7 tấn | 7.0 tấn | Vũ Văn Cường | Đang đi |
| 30K-67890 | Xe tải 10 tấn | 10.0 tấn | Ngô Văn Sơn | Sẵn sàng |
| 29C-78901 | Xe tải 1.5 tấn | 1.5 tấn | Đinh Văn Long | Sẵn sàng |
| 30H-89012 | Xe tải 3.5 tấn | 3.5 tấn | Trịnh Văn Hải | Bảo trì |
| 29C-90123 | Xe tải 2.5 tấn | 2.5 tấn | (Chưa gán) | Sẵn sàng |
| 30G-01234 | Xe tải 5 tấn | 5.0 tấn | (Chưa gán) | Sẵn sàng |

---

## 4. Đơn hàng (30 đơn)

### Phân bố theo trạng thái:
- **Chờ xử lý**: 5 đơn
- **Đã gán**: 5 đơn
- **Đang giao**: 5 đơn
- **Hoàn thành**: 13 đơn
- **Hủy**: 2 đơn

### Địa điểm thực tế (GPS coordinates):
Tất cả đơn hàng sử dụng tọa độ GPS thực tế của các địa điểm ở Việt Nam:
- Hà Nội (Hai Bà Trưng, Cầu Giấy, Thanh Xuân, Đống Đa, Hoàn Kiếm, Long Biên, Gia Lâm, Hà Đông, Đông Anh)
- Các tỉnh lân cận (Hải Phòng, Bắc Ninh, Hưng Yên, Hải Dương, Nam Định, Thái Bình, Ninh Bình, Phú Thọ, Vĩnh Phúc, Bắc Giang, Thái Nguyên)

### Đặc điểm:
- Khối lượng: 100kg - 5000kg
- Giá cước: Tính theo công thức `(khối lượng × 5) + (khoảng cách × 100,000)`
- Một số đơn có ghi chú đặc biệt: "Hàng dễ vỡ", "Giao trong giờ hành chính"

---

## 5. Chuyến đi (10 chuyến)

### Phân bố theo trạng thái:
- **Đang thực hiện**: 2 chuyến
- **Hoàn thành**: 6 chuyến
- **Chưa bắt đầu**: 2 chuyến

### Đặc điểm:
- Mỗi chuyến được gán 1-3 đơn hàng (ghép đơn)
- Quãng đường: 50km - 300km
- Có thời gian bắt đầu và kết thúc (nếu đã hoàn thành)
- Tự động cập nhật trạng thái đơn hàng trong chuyến

---

## Cách sử dụng dữ liệu mẫu

### Đăng nhập thử nghiệm:
1. **Admin**: Quản lý toàn hệ thống
   - Username: `admin` / Password: `Admin@123`

2. **Điều hành**: Quản lý đơn hàng, gán chuyến đi
   - Username: `dieuhanh01` / Password: `DieuHanh@123`

3. **Tài xế**: Xem lịch trình, báo cáo sự cố
   - Username: `taixe01` / Password: `TaiXe@123`

4. **Kế toán**: Xem báo cáo doanh thu
   - Username: `ketoan01` / Password: `KeToan@123`

### Kiểm tra dữ liệu trong SQL Server:
```sql
-- Xem tổng quan
SELECT 'Users' AS TableName, COUNT(*) AS Count FROM AspNetUsers
UNION ALL SELECT 'Customers', COUNT(*) FROM Customers
UNION ALL SELECT 'Vehicles', COUNT(*) FROM Vehicles
UNION ALL SELECT 'Orders', COUNT(*) FROM Orders
UNION ALL SELECT 'Trips', COUNT(*) FROM Trips
UNION ALL SELECT 'TripDetails', COUNT(*) FROM TripDetails;

-- Xem đơn hàng theo trạng thái
SELECT TrangThai, COUNT(*) AS SoLuong
FROM Orders
GROUP BY TrangThai;

-- Xem chuyến đi đang hoạt động
SELECT t.Id, v.BienSo, u.FullName AS TaiXe, t.TrangThai, t.ThoiGianBatDau
FROM Trips t
JOIN Vehicles v ON t.XeId = v.Id
JOIN AspNetUsers u ON t.TaiXeId = u.Id
WHERE t.TrangThai IN ('ChuaBatDau', 'DangThucHien');
```

---

## Lưu ý

> [!IMPORTANT]
> Dữ liệu mẫu sẽ được seed **MỖI KHI** ứng dụng khởi động. Nếu muốn tắt tính năng này, comment đoạn code seed trong `Program.cs`.

> [!TIP]
> Để reset dữ liệu về trạng thái ban đầu, xóa database và chạy lại migration:
> ```bash
> dotnet ef database drop
> dotnet ef database update
> dotnet run
> ```

> [!NOTE]
> Tất cả tọa độ GPS đều là tọa độ thực tế, có thể hiển thị chính xác trên bản đồ Leaflet.js hoặc Google Maps.
