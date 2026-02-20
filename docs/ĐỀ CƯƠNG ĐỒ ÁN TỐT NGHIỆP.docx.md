

| TRƯỜNG ĐẠI HỌC GTVT KHOA CÔNG NGHỆ THÔNG TIN  | CỘNG HOÀ XÃ HỘI CHỦ NGHĨA VIỆT NAM Độc lập \- Tự do \- Hạnh phúc  |
| :---: | :---: |

*Hà Nội, ngày    tháng  02  năm 2025*

# **ĐỀ CƯƠNG ĐỒ ÁN TỐT NGHIỆP**

**Tên đề tài**: Xây dựng hệ thống quản lí vận tải tích hợp giám sát thời gian thực SmartLogistics-UTC.

1. **Nội dung, phạm vi của đề tài**  
- Nội dung: Đề tài tập trung vào việc xây dựng hệ thống quản lý vận tải cung cấp các chức năng chính sau:  
* Quản trị hệ thống (Admin): Quản lý nhân sự, cấp phát tài khoản, phân quyền 

* Điều phối vận tải (DieuHanh): Tiếp nhận đơn hàng, quản lý trạng thái xe, thực hiện gán tài xế và xe vào các chuyến đi theo lộ trình địa điểm. Điều phối thông minh ghép đơn hàng theo tuyến trùng nhau và ghép đơn ở gần vị trí.

* Tài Xế:  Xem lịch trình, cập nhật trạng thái chuyến đi và ghi nhận sự cố phát sinh trên đường.

* Kiểm soát tài chính (KeToan): Thống kê doanh thu.

- Phạm vi đề tài:  
* Nền tảng: Triển khai trên môi trường Web với thiết kế Responsive, đảm bảo hiển thị tối ưu trên Desktop cho văn phòng và trình duyệt di động (iPhone) cho tài xế.   

* Kỹ thuật: Sử dụng Framework ASP.NET Core MVC kết hợp Entity Framework Core để quản lý và vận hành logic hệ thống cơ sở dữ liệu trên SQL Server.

* Giới hạn: Tập trung giải quyết luồng nghiệp vụ điều phối vận tải nội địa, tích hợp API bản đồ và thư viện OCR sẵn có để hỗ trợ nhận dạng thông tin, không đi sâu vào việc xây dựng các thuật toán AI phức tạp.   

* Thực nghiệm: Sử dụng kỹ thuật Tunnel qua Ngrok để triển khai mô hình Client-Server, cho phép demo tương tác trực tiếp giữa Laptop Admin và thiết bị di động cá nhân trong môi trường mạng thực tế.   

2. **Công nghệ, công cụ và ngôn ngữ lập trình**

*Ngôn ngữ lập trình:*

- C\#  
- JavaScript  
- SQL

*Công nghệ:*

- ASP.NET Core MVC.  
- Entity Framework Core.  
- SignalR: Kỹ thuật truyền tin thời gian thực để đồng bộ iPhone và Laptop.  
- Leaflet.js: Thư viện bản đồ số phục vụ giám sát hành trình xe.

*Công cụ:*

- Visual Studio 2022\.  
- SQL Server Management Studio (SSMS).  
- Ngrok.  
- Git.

3. **Các kết quả chính dự kiến đạt được**   
- Tài liệu đặc tả phần mềm  
- Đề tài gồm các chức năng:  
  * Đăng ký, đăng nhập, quản lý thông tin tài khoản.  
  * Xây dựng thành công ứng dụng web hoàn thiện, hoạt động ổn định trên môi trường Web Desktop (dành cho quản lý) và Mobile Web (dành cho tài xế).  
  * Khả năng tương tác: Hệ thống được cấu hình qua đường truyền Tunnel (Ngrok), cho phép tài xế truy cập và thực hiện các thao tác nghiệp vụ thực tế trên thiết bị di động cá nhân.  
  * Tính năng giám sát Real-time: Triển khai kỹ thuật SignalR giúp đồng bộ hóa dữ liệu tức thì giữa thiết bị di động của tài xế và bản đồ giám sát của người điều hành.