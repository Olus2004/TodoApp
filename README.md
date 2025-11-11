
# 🧭 Task Management System (Hệ thống Quản lý Công Việc)

## 📌 Giới thiệu

**Task Management System** là một nền tảng giúp doanh nghiệp, tổ chức hoặc nhóm làm việc **quản lý công việc, dự án và hiệu suất** một cách hiệu quả.
Hệ thống hỗ trợ **phân công nhiệm vụ, theo dõi tiến độ, gửi thông báo tự động và tạo báo cáo thống kê**, giúp người quản lý dễ dàng đưa ra quyết định dựa trên dữ liệu thực tế.

---

## 🎯 Mục tiêu dự án

* Tự động hóa quy trình giao việc – theo dõi – đánh giá.
* Hỗ trợ nhiều vai trò người dùng: **Admin, Leader, Member, Guest**.
* Cung cấp **thông báo và nhắc nhở tự động**.
* Sinh **báo cáo, biểu đồ hiệu suất nhóm và cá nhân**.
* Thiết kế **UI thân thiện, responsive**, dễ mở rộng sang web/mobile app.

---

## 🧩 Chức năng chính

### 👤 Member

* Đăng nhập/Đăng xuất, đổi mật khẩu.
* Xem danh sách công việc và cập nhật tiến độ (%).
* Gửi bình luận, đính kèm tài liệu, nhận thông báo khi có thay đổi.

### 🧑‍💼 Leader

* Tạo / sửa / xóa / phân công công việc.
* Theo dõi tiến độ nhóm bằng **biểu đồ, bảng thống kê**.
* Gửi thông báo, nhắc nhở deadline.

### 🧑‍💻 Admin

* Quản lý tài khoản, phân quyền, theo dõi nhật ký hoạt động.
* Quản lý dự án, nhóm, công việc, lịch nhóm.
* Xuất báo cáo (PDF, Excel), thống kê hiệu suất.

### 👀 Guest

* Chỉ được xem các dự án/công việc được chia sẻ.
* Không có quyền chỉnh sửa hay xóa dữ liệu.

---

## ⚙️ Yêu cầu phi chức năng

### 💡 Hiệu năng

* Thời gian phản hồi < **3 giây** cho thao tác CRUD.
* Hỗ trợ **1000+ người dùng đồng thời**.
* Sử dụng **Entity Framework Core** tối ưu (Include, pagination, caching).

### 🔒 Bảo mật

* **JWT + Refresh Token** cho xác thực phiên.
* Mã hóa mật khẩu bằng **SHA-256/HMAC**.
* Kết nối **HTTPS (SSL/TLS)**, chống **SQL Injection, XSS, CSRF**.
* Kiểm soát truy cập nghiêm ngặt theo vai trò.

### 🌐 Mở rộng & Triển khai

* Thiết kế **module hóa**, dễ mở rộng.
* Hỗ trợ **API tích hợp** (SMTP, Google Calendar, Slack, ...).
* Triển khai trên **IIS / Docker / Azure / AWS**.

### 🧱 Ổn định & Bảo trì

* **Uptime ≥ 99%**, có audit log & error log.
* Kiến trúc nhiều tầng (**Controller – Service – Repository**).
* Tuân thủ **Clean Code** và dễ nâng cấp.

---

## 🖥️ Giao diện người dùng (UI)

* **Dashboard**: Tổng quan tiến độ, biểu đồ công việc.
* **Task Board (Kanban/List)**: Quản lý trạng thái công việc trực quan.
* **Task Detail**: Hiển thị mô tả, người phụ trách, bình luận, tệp đính kèm.
* **Reports**: Biểu đồ hiệu suất nhóm/dự án.
* **User Settings**: Cấu hình thông báo, ngôn ngữ, thông tin cá nhân.

---

## 🧠 Kiến trúc & Công nghệ

### 🏗 Backend

* **Language/Framework:** C# (.NET 8 – ASP.NET Core Web API)
* **ORM:** Entity Framework Core
* **Database:** MySQL / SQL Server
* **Security:** JWT + Refresh Token
* **Testing:** Swagger / Postman
* **Architecture:** 3-Layer (Controller → Service → Repository)

### 💻 Frontend

* **Language:** HTML, CSS, JavaScript
* **Framework:** React.js
* **UI Library:** Tailwind CSS
* **API Communication:** Axios / Fetch API

### ☁️ Hạ tầng & Công cụ

* **Hosting:** IIS / Docker / Cloud (Azure, AWS EC2)
* **Source Control:** Git + GitHub
* **CI/CD:** (Tùy chọn) GitHub Actions / Azure DevOps

---

## 📊 Mở rộng trong tương lai

* Module **Quản lý chi phí dự án**
* **Đánh giá hiệu suất theo KPI**
* **Chatbot hỗ trợ người dùng**

