# 📦 Hướng dẫn cài đặt TodoApp Frontend

## Yêu cầu hệ thống

### 1. Node.js và npm
- **Node.js**: phiên bản 18.x trở lên
- **npm**: đi kèm với Node.js (hoặc sử dụng yarn/pnpm)

#### Kiểm tra đã cài đặt chưa:
```bash
node --version
npm --version
```

#### Nếu chưa có, cài đặt Node.js:
- **Windows/Mac**: Tải từ [nodejs.org](https://nodejs.org/)
- **Hoặc dùng nvm** (Node Version Manager):
  ```bash
  # Windows (nvm-windows)
  nvm install 18
  nvm use 18
  
  # Mac/Linux
  nvm install 18
  nvm use 18
  ```

## 🚀 Các bước cài đặt

### Bước 1: Cài đặt Dependencies

Mở terminal/command prompt tại thư mục `TodoAppFrontend` và chạy:

```bash
npm install
```

Lệnh này sẽ cài đặt tất cả các packages cần thiết:
- React 18
- Vite
- React Router
- Tailwind CSS
- Axios
- Lucide React
- và các dependencies khác

**Thời gian**: Khoảng 2-5 phút tùy tốc độ mạng

### Bước 2: Cấu hình môi trường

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

Sau đó mở file `.env` và thêm:
```env
VITE_API_URL=http://localhost:5157/api
```

### Bước 3: Đảm bảo API Backend đang chạy

Trước khi chạy Frontend, bạn cần đảm bảo API Backend đã được khởi động:

1. Mở terminal khác
2. Di chuyển đến thư mục `TodoAppApi`
3. Chạy API:
   ```bash
   dotnet run
   ```
4. API sẽ chạy tại: `http://localhost:5157`

### Bước 4: Chạy Frontend

Quay lại terminal của Frontend và chạy:

```bash
npm run dev
```

Ứng dụng sẽ tự động mở tại: **http://localhost:5196**

## 📋 Checklist cài đặt

- [ ] Node.js 18+ đã được cài đặt
- [ ] npm đã được cài đặt
- [ ] Đã chạy `npm install` thành công
- [ ] Đã tạo file `.env` với `VITE_API_URL=http://localhost:5157/api`
- [ ] API Backend đang chạy tại `http://localhost:5157`
- [ ] Đã chạy `npm run dev` và ứng dụng mở tại `http://localhost:5196`

## 🔧 Troubleshooting

### Lỗi: "npm: command not found"
**Giải pháp**: Cài đặt Node.js từ [nodejs.org](https://nodejs.org/)

### Lỗi: "Cannot find module"
**Giải pháp**: 
```bash
rm -rf node_modules package-lock.json
npm install
```

### Lỗi: "Port 5196 already in use"
**Giải pháp**: 
- Đóng ứng dụng đang dùng port 5196
- Hoặc thay đổi port trong `vite.config.js`:
  ```js
  server: {
    port: 3000, // Thay đổi port khác
  }
  ```

### Lỗi CORS khi gọi API
**Giải pháp**: 
1. Kiểm tra API Backend đang chạy
2. Kiểm tra CORS đã được cấu hình trong `TodoAppApi/Program.cs`
3. Kiểm tra `VITE_API_URL` trong file `.env`

### Lỗi: "Failed to fetch"
**Giải pháp**:
1. Đảm bảo API Backend đang chạy
2. Kiểm tra URL trong `.env` đúng
3. Kiểm tra firewall/antivirus không chặn kết nối

## 🎯 Lệnh thường dùng

```bash
# Cài đặt dependencies
npm install

# Chạy development server
npm run dev

# Build cho production
npm run build

# Preview production build
npm run preview

# Chạy linter
npm run lint
```

## 📝 Lưu ý quan trọng

1. **Luôn chạy API Backend trước** khi chạy Frontend
2. **Không commit file `.env`** vào Git (đã có trong `.gitignore`)
3. **Port 5196** là port mặc định của Frontend
4. **Port 5157** là port mặc định của API Backend

## ✅ Sau khi cài đặt thành công

Bạn sẽ thấy:
- Terminal hiển thị: `Local: http://localhost:5196`
- Browser tự động mở ứng dụng
- Có thể đăng ký/đăng nhập tài khoản mới
- Các chức năng CRUD hoạt động bình thường

Chúc bạn thành công! 🎉

