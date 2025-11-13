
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
* Hỗ trợ **Nhiều người dùng đồng thời**.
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

#### Ngôn ngữ & Framework
* **C#** (.NET 8.0)
* **ASP.NET Core Web API** (RESTful API)
* **Architecture:** 3-Layer (Controller → Service → Repository)

#### ORM & Database
* **Entity Framework Core** (v9.0.10)
* **Pomelo.EntityFrameworkCore.MySql** (v9.0.0)
* **MySQL** (Server Version 8.0.41+)
* **Entity Framework Core Migrations**

#### Bảo mật & Xác thực
* **JWT (JSON Web Tokens)** - `System.IdentityModel.Tokens.Jwt` (v8.2.1)
* **JWT Bearer Authentication** - `Microsoft.AspNetCore.Authentication.JwtBearer` (v8.0.11)
* **CORS (Cross-Origin Resource Sharing)**
* **HTTPS/SSL/TLS**

#### API Documentation & Testing
* **Swagger/OpenAPI** - `Swashbuckle.AspNetCore` (v6.6.2)
* **Postman** (API Testing)

#### Dependency Injection & Logging
* **Microsoft.Extensions.DependencyInjection** (v9.0.10)
* **Microsoft.Extensions.Logging.Console** (v9.0.10)

#### Containerization & Deployment
* **Docker** (Windows Containers)
* **Microsoft.VisualStudio.Azure.Containers.Tools.Targets** (v1.22.1)
* **.NET 8.0 Runtime** (mcr.microsoft.com/dotnet/aspnet:8.0)
* **.NET 8.0 SDK** (mcr.microsoft.com/dotnet/sdk:8.0)

#### Development Tools
* **Microsoft.EntityFrameworkCore.Design** (v9.0.10)
* **Microsoft.EntityFrameworkCore.Tools** (v9.0.10)
* **Microsoft.EntityFrameworkCore.Tools.DotNet** (v2.0.3)
* **Microsoft.VisualStudio.Web.CodeGeneration.Design** (v9.0.0)

### 💻 Frontend

#### Framework & Library
* **React.js** (v18.2.0)
* **React DOM** (v18.2.0)
* **React Router DOM** (v6.20.0) - Client-side routing

#### Build Tools & Bundler
* **Vite** (v5.0.8) - Build tool và dev server
* **@vitejs/plugin-react** (v4.2.1) - Vite plugin cho React

#### UI & Styling
* **Tailwind CSS** (v3.3.6) - Utility-first CSS framework
* **PostCSS** (v8.4.32) - CSS processing
* **Autoprefixer** (v10.4.16) - CSS vendor prefixing
* **Lucide React** (v0.294.0) - Icon library

#### HTTP Client
* **Axios** (v1.6.2) - Promise-based HTTP client

#### Code Quality & Linting
* **ESLint** (v8.55.0) - JavaScript/JSX linter
* **eslint-plugin-react** (v7.33.2)
* **eslint-plugin-react-hooks** (v4.6.0)
* **eslint-plugin-react-refresh** (v0.4.5)

#### TypeScript Support (Development)
* **@types/react** (v18.2.43)
* **@types/react-dom** (v18.2.17)

### 🗄️ Database

* **MySQL** (Version 8.0.41+)
* **Entity Framework Core Migrations** - Database versioning
* **Connection String:** MySQL connection với authentication

### 🛠️ Development Environment

* **Visual Studio 2022** (v17.14.36603.0)
* **.NET 8.0 SDK**
* **Node.js** & **npm** (cho Frontend)
* **Docker Desktop** (cho containerization)
* **Git** (Version control)

### 🚀 Deployment & DevOps

* **Docker** - Containerization
* **Windows Containers** - Container platform
* **IIS** - Web server (Windows)
* **Azure / AWS** - Cloud deployment (hỗ trợ)

### 📦 Package Management

* **NuGet** - .NET package manager
* **npm** - Node.js package manager
* **package-lock.json** - Dependency locking

### 🔧 Configuration Files

* **appsettings.json** - Application configuration
* **vite.config.js** - Vite build configuration
* **tailwind.config.js** - Tailwind CSS configuration
* **postcss.config.js** - PostCSS configuration
* **Dockerfile** - Docker image configuration
* **.csproj** - .NET project files

---



