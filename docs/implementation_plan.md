# Kế hoạch Triển khai SmartLogistics-UTC

## Mục tiêu
Xây dựng hệ thống quản lý vận tải tích hợp giám sát thời gian thực với các vai trò: Admin, Điều hành, Tài xế, Kế toán.

## Công nghệ & Công cụ
- **Backend/Frontend**: ASP.NET Core MVC (.NET 8/9).
- **Database**: SQL Server 2019+, Entity Framework Core.
- **Real-time**: SignalR (cập nhật vị trí, trạng thái đơn hàng).
- **Bản đồ**: Leaflet.js (OpenStreetMap) - Miễn phí và dễ tích hợp.
- **Deployment/Test**: IIS Express / Kestrel + Ngrok (Tunneling).

## Cấu trúc Dự án
Dự kiến tạo Solution `SmartLogistics-UTC.sln` với các project:
- `SmartLogistics.Web`: Project chính MVC.
- `SmartLogistics.Data`: Chứa Entity Framework Context và Global Models (nếu cần tách biệt).
- `SmartLogistics.Models`: Các class Model.
*(Để đơn giản và phát triển nhanh, có thể gộp chung vào 1 project MVC ban đầu)*

## Thiết kế Cơ sở dữ liệu (Sơ bộ)
- **AppUser**: Kế thừa `IdentityUser`, thêm `FullName`, `UserType` (Enum: Admin, DieuHanh, TaiXe, KeToan).
- **Vehicle (Xe)**: `Id`, `BienSo`, `LoaiXe`, `TringTrang`, `TaiXeId` (FK).
- **Order (DonHang)**: `Id`, `KhachHang`, `DiemDi`, `DiemDen`, `TrangThai`, `KhoeLuong`, `GiaCuoc`.
- **Trip (ChuyenDi)**: `Id`, `XeId`, `TaiXeId`, `ThoiGianBatDau`, `ThoiGianKetThuc`, `LoTrinh` (JSON/String lưu tọa độ).
- **TripDetail (ChiTietChuyenDi)**: Liên kết `Trip` và `Order` (Một chuyến đi có thể ghép nhiều đơn).
- **Incident (SuCo)**: `Id`, `ChuyenDiId`, `MoTa`, `HinhAnh`, `ThoiGian`.

## Các Phân hệ Chức năng

### 1. Phân hệ Admin & Quản lý
- Sử dụng **Area** hoặc **Role-based Authorization** để phân chia quyền hạn.
- **Admin**: CRUD User, Phân quyền.
- **Điều hành (Dispatcher)**:
  - Dashboard bản đồ: Hiển thị vị trí các xe (lấy từ SignalR).
  - Quản lý đơn hàng: Tạo mới, duyệt đơn.
  - Lập lịch: Gán đơn hàng cho xe/tài xế cụ thể.

### 2. Phân hệ Tài xế (Mobile Web)
- Giao diện tối giản, nút bấm lớn.
- **Trang chủ**: Danh sách chuyến đi được phân công.
- **Chi tiết chuyến đi**:
  - Nút "Bắt đầu", "Kết thúc".
  - Nút "Báo cáo sự cố".
  - Tự động gửi tọa độ GPS về Server qua SignalR (chu kỳ 10s-30s/lần).

### 3. Phân hệ Khách hàng / Kế toán
- **Kế toán**: Xem báo cáo doanh thu theo ngày/tháng/quý (Query từ bảng Order/Trip).

## Kế hoạch Thực hiện (Task Breakdown)
1. **Khởi tạo**: Tạo Project, Cài đặt NuGet (EF Core, Identity, SignalR).
2. **Database**: Tạo Models, DbContext, chạy Migration.
3. **Identity**: Seed dữ liệu mẫu (1 Admin, 1 Điều hành, 2 Tài xế).
4. **Chức năng Core**:
   - CRUD Xe, Đơn hàng.
   - Logic Gán đơn hàng.
5. **Real-time**:
   - Tạo `Hub` SignalR.
   - JS Client cho Tài xế (gửi tọa độ).
   - JS Client cho Điều hành (nhận tọa độ và vẽ lên bản đồ).
6. **Deploy & Test**:
   - Chạy Localhost.
   - Cài đặt Ngrok: `ngrok http https://localhost:port`.
   - Dùng điện thoại truy cập link Ngrok để test GPS.

## Lệnh xác minh (Verification)
- Kiểm tra kết nối Database.
- Test login từng vai trò.
- Test gửi nhận tin nhắn SignalR (Console log).
