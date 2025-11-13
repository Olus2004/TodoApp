# 🎨 Cách chạy giao diện (Frontend)

## 📋 Yêu cầu

- **Node.js** 18.x trở lên
- **npm** (đi kèm với Node.js)
- **API Backend** đang chạy tại `http://localhost:5157` (tùy chọn, nhưng cần để có dữ liệu)

## 🚀 Các bước chạy Frontend

### Bước 1: Kiểm tra Node.js đã cài đặt

```bash
node --version
npm --version
```

**Kết quả mong đợi**: Node.js >= 18.x

**Nếu chưa có**: Tải từ https://nodejs.org/ (chọn LTS version)

### Bước 2: Di chuyển vào thư mục Frontend

```bash
cd TodoAppFrontend
```

### Bước 3: Cài đặt dependencies (chỉ lần đầu)

```bash
npm install
```

**Lưu ý**: Chỉ cần chạy lần đầu hoặc khi có thay đổi trong `package.json`

**Thời gian**: Khoảng 2-5 phút

### Bước 4: Tạo file .env (nếu chưa có)

Tạo file `.env` trong thư mục `TodoAppFrontend`:

**Windows (PowerShell):**
```powershell
New-Item -Path .env -ItemType File
```

**Windows (CMD):**
```cmd
type nul > .env
```

**Mac/Linux:**
```bash
touch .env
```

Mở file `.env` và thêm:
```env
VITE_API_URL=http://localhost:5157/api
```

### Bước 5: Chạy Frontend

```bash
npm run dev
```

## ✅ Kết quả

Sau khi chạy `npm run dev`, bạn sẽ thấy:

```
  VITE v5.0.8  ready in 500 ms

  ➜  Local:   http://localhost:5196/
  ➜  Network: use --host to expose
```

**Mở browser và truy cập**: `http://localhost:5196`

## 🎯 Lệnh đầy đủ (copy-paste)

```bash
# 1. Vào thư mục Frontend
cd TodoAppFrontend

# 2. Cài đặt dependencies (chỉ lần đầu)
npm install

# 3. Tạo file .env và thêm: VITE_API_URL=http://localhost:5157/api

# 4. Chạy Frontend
npm run dev
```

## 📝 Các lệnh khác

```bash
# Build cho production
npm run build

# Preview production build
npm run preview

# Chạy linter
npm run lint
```

## ⚠️ Lưu ý quan trọng

1. **API Backend nên chạy trước** để Frontend có thể kết nối
   - Chạy API: `cd TodoAppApi && dotnet run`
   - API chạy tại: `http://localhost:5157`

2. **Port 5196** là port mặc định
   - Nếu port bị chiếm, Vite sẽ tự động đề xuất port khác

3. **Hot Reload**: Khi bạn sửa code, browser sẽ tự động refresh

## 🐛 Khắc phục lỗi

### Lỗi: "npm: command not found"
→ Cài đặt Node.js từ https://nodejs.org/

### Lỗi: "Port 5196 already in use"
→ Đóng ứng dụng đang dùng port hoặc Vite sẽ tự động đổi port

### Lỗi: "Cannot find module"
→ Chạy lại `npm install`

### Lỗi: "Failed to fetch" khi gọi API
→ Kiểm tra:
1. API Backend đang chạy tại `http://localhost:5157`
2. File `.env` có `VITE_API_URL=http://localhost:5157/api`
3. CORS đã được cấu hình trong API

## 🎉 Sau khi chạy thành công

Bạn sẽ thấy:
- ✅ Browser tự động mở ứng dụng
- ✅ Giao diện đăng nhập/đăng ký
- ✅ Có thể đăng ký tài khoản mới
- ✅ Các chức năng CRUD hoạt động

## 📱 Tính năng giao diện

- 🎨 Modern UI với Tailwind CSS
- 📱 Responsive (hoạt động trên mobile)
- ⚡ Fast với Vite
- 🔄 Hot reload khi sửa code
- 🎯 Intuitive navigation

Chúc bạn thành công! 🚀

