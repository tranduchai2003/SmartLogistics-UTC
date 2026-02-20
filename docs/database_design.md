# Thiết kế Cơ sở dữ liệu - SmartLogistics-UTC

## Tổng quan
Hệ thống quản lý vận tải với các vai trò: Admin, Điều hành, Tài xế, Kế toán. Cần quản lý xe, đơn hàng, chuyến đi, sự cố và theo dõi thời gian thực.

## Sơ đồ ERD (Entity Relationship Diagram)

```mermaid
erDiagram
    AppUser ||--o{ Vehicle : "manages"
    AppUser ||--o{ Trip : "drives"
    Vehicle ||--o{ Trip : "assigned to"
    Customer ||--o{ Order : "places"
    Order ||--o{ TripDetail : "included in"
    Trip ||--o{ TripDetail : "contains"
    Trip ||--o{ Incident : "has"
    Trip ||--o{ TripLocation : "tracks"

    AppUser {
        string Id PK
        string UserName
        string Email
        string FullName
        int UserType "Admin, DieuHanh, TaiXe, KeToan"
    }

    Customer {
        int Id PK
        string TenKhachHang
        string SoDienThoai
        string DiaChi
        string Email
        datetime NgayTao
    }

    Vehicle {
        int Id PK
        string BienSo UK
        string LoaiXe "Xe tải nhỏ, Xe tải trung, Xe tải lớn"
        decimal TrongTai "Tấn"
        string TrangThai "SanSang, DangDi, BaoTri"
        string TaiXeId FK
        datetime NgayDangKy
    }

    Order {
        int Id PK
        int KhachHangId FK
        string DiemDi
        decimal DiemDiLat
        decimal DiemDiLng
        string DiemDen
        decimal DiemDenLat
        decimal DiemDenLng
        decimal KhoiLuong "Kg"
        decimal GiaCuoc "VND"
        string TrangThai "ChoXuLy, DaGan, DangGiao, HoanThanh, Huy"
        string GhiChu
        datetime NgayTao
        datetime NgayGiaoHang
    }

    Trip {
        int Id PK
        int XeId FK
        string TaiXeId FK
        datetime ThoiGianBatDau
        datetime ThoiGianKetThuc
        string TrangThai "ChuaBatDau, DangThucHien, HoanThanh, Huy"
        decimal TongKhoangCach "Km"
        string GhiChu
    }

    TripDetail {
        int Id PK
        int ChuyenDiId FK
        int DonHangId FK
        int ThuTu "Thứ tự giao hàng"
        string TrangThai "ChuaGiao, DangGiao, DaGiao"
        datetime ThoiGianGiao
    }

    Incident {
        int Id PK
        int ChuyenDiId FK
        string LoaiSuCo "ChayXe, TaiNan, HuHong, Khac"
        string MoTa
        string HinhAnh "URL/Path"
        decimal ViTriLat
        decimal ViTriLng
        datetime ThoiGian
        string TrangThai "DangXuLy, DaXuLy"
    }

    TripLocation {
        int Id PK
        int ChuyenDiId FK
        decimal Latitude
        decimal Longitude
        decimal TocDo "Km/h"
        datetime ThoiGian
    }
```

## Chi tiết các bảng

### 1. AppUser (Đã có - Identity)
Quản lý người dùng hệ thống với các vai trò khác nhau.

**Lưu ý:** Bảng này đã được tạo bởi Identity, chỉ cần thêm:
- `FullName`: Họ tên
- `UserType`: Enum (Admin, DieuHanh, TaiXe, KeToan)

---

### 2. Customer (Khách hàng)
Quản lý thông tin khách hàng đặt đơn hàng.

| Trường | Kiểu | Mô tả |
|--------|------|-------|
| Id | int | Primary Key, Identity |
| TenKhachHang | string(200) | Tên khách hàng, Required |
| SoDienThoai | string(20) | Số điện thoại, Required |
| DiaChi | string(500) | Địa chỉ |
| Email | string(100) | Email liên hệ |
| NgayTao | DateTime | Ngày tạo, Default: Now |

---

### 3. Vehicle (Xe)
Quản lý thông tin phương tiện vận tải.

| Trường | Kiểu | Mô tả |
|--------|------|-------|
| Id | int | Primary Key, Identity |
| BienSo | string(20) | Biển số xe, Unique, Required |
| LoaiXe | string(100) | Loại xe (Xe tải nhỏ, trung, lớn) |
| TrongTai | decimal(10,2) | Trọng tải (tấn) |
| TrangThai | string(50) | SanSang, DangDi, BaoTri |
| TaiXeId | string | FK -> AppUser.Id (nullable) |
| NgayDangKy | DateTime | Ngày đăng ký xe |

**Index:** BienSo (Unique), TaiXeId

---

### 4. Order (Đơn hàng)
Quản lý đơn hàng vận chuyển từ khách hàng.

| Trường | Kiểu | Mô tả |
|--------|------|-------|
| Id | int | Primary Key, Identity |
| KhachHangId | int | FK -> Customer.Id |
| DiemDi | string(500) | Địa chỉ điểm đi |
| DiemDiLat | decimal(10,7) | Vĩ độ điểm đi |
| DiemDiLng | decimal(10,7) | Kinh độ điểm đi |
| DiemDen | string(500) | Địa chỉ điểm đến |
| DiemDenLat | decimal(10,7) | Vĩ độ điểm đến |
| DiemDenLng | decimal(10,7) | Kinh độ điểm đến |
| KhoiLuong | decimal(10,2) | Khối lượng (kg) |
| GiaCuoc | decimal(18,2) | Giá cước (VND) |
| TrangThai | string(50) | ChoXuLy, DaGan, DangGiao, HoanThanh, Huy |
| GhiChu | string(1000) | Ghi chú |
| NgayTao | DateTime | Ngày tạo đơn |
| NgayGiaoHang | DateTime | Ngày dự kiến giao |

**Index:** KhachHangId, TrangThai, NgayTao

---

### 5. Trip (Chuyến đi)
Quản lý chuyến đi của xe và tài xế.

| Trường | Kiểu | Mô tả |
|--------|------|-------|
| Id | int | Primary Key, Identity |
| XeId | int | FK -> Vehicle.Id, Required |
| TaiXeId | string | FK -> AppUser.Id, Required |
| ThoiGianBatDau | DateTime | Thời gian bắt đầu |
| ThoiGianKetThuc | DateTime | Thời gian kết thúc (nullable) |
| TrangThai | string(50) | ChuaBatDau, DangThucHien, HoanThanh, Huy |
| TongKhoangCach | decimal(10,2) | Tổng quãng đường (km) |
| GhiChu | string(1000) | Ghi chú |

**Index:** XeId, TaiXeId, TrangThai

---

### 6. TripDetail (Chi tiết chuyến đi)
Liên kết giữa chuyến đi và đơn hàng (một chuyến đi có thể ghép nhiều đơn).

| Trường | Kiểu | Mô tả |
|--------|------|-------|
| Id | int | Primary Key, Identity |
| ChuyenDiId | int | FK -> Trip.Id, Required |
| DonHangId | int | FK -> Order.Id, Required |
| ThuTu | int | Thứ tự giao hàng trong chuyến |
| TrangThai | string(50) | ChuaGiao, DangGiao, DaGiao |
| ThoiGianGiao | DateTime | Thời gian giao hàng (nullable) |

**Index:** ChuyenDiId, DonHangId
**Unique:** (ChuyenDiId, DonHangId) - Một đơn không thể xuất hiện 2 lần trong cùng chuyến

---

### 7. Incident (Sự cố)
Ghi nhận sự cố phát sinh trong chuyến đi.

| Trường | Kiểu | Mô tả |
|--------|------|-------|
| Id | int | Primary Key, Identity |
| ChuyenDiId | int | FK -> Trip.Id, Required |
| LoaiSuCo | string(100) | ChayXe, TaiNan, HuHong, Khac |
| MoTa | string(2000) | Mô tả chi tiết sự cố |
| HinhAnh | string(500) | Đường dẫn ảnh (nullable) |
| ViTriLat | decimal(10,7) | Vĩ độ vị trí sự cố |
| ViTriLng | decimal(10,7) | Kinh độ vị trí sự cố |
| ThoiGian | DateTime | Thời gian xảy ra sự cố |
| TrangThai | string(50) | DangXuLy, DaXuLy |

**Index:** ChuyenDiId, ThoiGian

---

### 8. TripLocation (Vị trí chuyến đi - Real-time tracking)
Lưu lịch sử vị trí GPS của xe trong chuyến đi.

| Trường | Kiểu | Mô tả |
|--------|------|-------|
| Id | int | Primary Key, Identity |
| ChuyenDiId | int | FK -> Trip.Id, Required |
| Latitude | decimal(10,7) | Vĩ độ |
| Longitude | decimal(10,7) | Kinh độ |
| TocDo | decimal(6,2) | Tốc độ (km/h) |
| ThoiGian | DateTime | Thời gian ghi nhận |

**Index:** ChuyenDiId, ThoiGian

---

## Quan hệ giữa các bảng

1. **AppUser - Vehicle**: 1-N (Một tài xế có thể được gán nhiều xe, nhưng mỗi xe chỉ có 1 tài xế chính)
2. **AppUser - Trip**: 1-N (Một tài xế thực hiện nhiều chuyến đi)
3. **Vehicle - Trip**: 1-N (Một xe thực hiện nhiều chuyến đi)
4. **Customer - Order**: 1-N (Một khách hàng đặt nhiều đơn hàng)
5. **Order - TripDetail**: 1-N (Một đơn hàng có thể được giao trong nhiều chuyến - trường hợp chia nhỏ)
6. **Trip - TripDetail**: 1-N (Một chuyến đi chứa nhiều đơn hàng)
7. **Trip - Incident**: 1-N (Một chuyến đi có thể có nhiều sự cố)
8. **Trip - TripLocation**: 1-N (Một chuyến đi có nhiều điểm GPS tracking)

## Lưu ý kỹ thuật

### Enum Types
Nên tạo các enum trong C# cho:
- `UserType`: Admin, DieuHanh, TaiXe, KeToan
- `VehicleStatus`: SanSang, DangDi, BaoTri
- `OrderStatus`: ChoXuLy, DaGan, DangGiao, HoanThanh, Huy
- `TripStatus`: ChuaBatDau, DangThucHien, HoanThanh, Huy
- `IncidentType`: ChayXe, TaiNan, HuHong, Khac

### Indexes
- Tất cả Foreign Keys nên có index
- Các trường thường xuyên filter (TrangThai, NgayTao) nên có index
- Trường Unique: BienSo (Vehicle)

### Cascade Delete
- Trip -> TripDetail: Cascade (Xóa chuyến đi thì xóa chi tiết)
- Trip -> Incident: Cascade (Xóa chuyến đi thì xóa sự cố)
- Trip -> TripLocation: Cascade (Xóa chuyến đi thì xóa lịch sử vị trí)
- Order -> TripDetail: Restrict (Không cho xóa đơn hàng nếu đã gán vào chuyến)
- Customer -> Order: Restrict (Không cho xóa khách hàng nếu có đơn hàng)

## Các bước tiếp theo
1. Tạo các Model classes trong C#
2. Cấu hình relationships trong DbContext
3. Tạo Migration
4. Seed dữ liệu mẫu
