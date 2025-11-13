# TodoApp Frontend

Frontend application cho TodoApp - Task Management System, được xây dựng với React.js và Tailwind CSS.

## 🚀 Công nghệ sử dụng

- **React 18** - UI Framework
- **Vite** - Build tool và dev server
- **React Router** - Routing
- **Tailwind CSS** - Styling
- **Axios** - HTTP client
- **Lucide React** - Icons

## 📦 Cài đặt

> **Xem hướng dẫn chi tiết**: [INSTALLATION.md](./INSTALLATION.md)

### Yêu cầu:
- **Node.js** 18.x trở lên
- **npm** (đi kèm với Node.js)
- **API Backend** đang chạy tại `http://localhost:5157`

### Các bước nhanh:

1. **Cài đặt dependencies:**
```bash
npm install
```

2. **Tạo file `.env`:**
```bash
# Windows (PowerShell)
New-Item -Path .env -ItemType File

# Mac/Linux
touch .env
```

3. **Thêm vào file `.env`:**
```env
VITE_API_URL=http://localhost:5157/api
```

4. **Chạy ứng dụng:**
```bash
npm run dev
```

## 🏃 Chạy ứng dụng

### Development mode:
```bash
npm run dev
```

Ứng dụng sẽ chạy tại `http://localhost:5196`

### Build cho production:
```bash
npm run build
```

### Preview production build:
```bash
npm run preview
```

## 📁 Cấu trúc thư mục

```
src/
├── components/       # Reusable components
│   ├── Layout.jsx
│   ├── Login.jsx
│   ├── Register.jsx
│   └── ProtectedRoute.jsx
├── pages/           # Page components
│   ├── Dashboard.jsx
│   ├── Todos.jsx
│   ├── Projects.jsx
│   ├── Notifications.jsx
│   ├── Calendar.jsx
│   └── Users.jsx
├── services/        # API services
│   ├── api.js
│   ├── authService.js
│   ├── todoService.js
│   ├── projectService.js
│   └── ...
├── context/         # React Context
│   └── AuthContext.jsx
├── App.jsx          # Main app component
├── main.jsx         # Entry point
└── index.css        # Global styles
```

## ✨ Tính năng

- ✅ Đăng nhập / Đăng ký
- ✅ Dashboard với thống kê
- ✅ Quản lý công việc (CRUD)
- ✅ Quản lý dự án (CRUD)
- ✅ Quản lý thông báo
- ✅ Lịch sự kiện
- ✅ Quản lý người dùng
- ✅ Responsive design
- ✅ Protected routes

## 🔌 API Integration

Frontend kết nối với API backend tại `http://localhost:5157/api` (mặc định).

**Lưu ý:** Đảm bảo API backend đang chạy và CORS đã được cấu hình đúng trong `TodoAppApi/Program.cs`.

## 🎨 UI/UX Features

- Modern và clean design với Tailwind CSS
- Responsive layout (mobile-friendly)
- Loading states
- Error handling
- Form validation
- Modal dialogs
- Toast notifications (có thể thêm)

## 📝 Scripts

- `npm run dev` - Chạy development server
- `npm run build` - Build cho production
- `npm run preview` - Preview production build
- `npm run lint` - Chạy ESLint

## 🔐 Authentication

Ứng dụng sử dụng localStorage để lưu thông tin user sau khi đăng nhập. Token được tự động thêm vào headers của mọi API request.

## 🐛 Troubleshooting

### Lỗi CORS
Nếu gặp lỗi CORS, kiểm tra:
1. API backend đang chạy
2. CORS đã được cấu hình trong `TodoAppApi/Program.cs`
3. API URL trong `.env` đúng

### Lỗi kết nối API
Kiểm tra:
1. API backend đang chạy tại port 5157
2. File `.env` có `VITE_API_URL` đúng
3. Network tab trong browser console để xem chi tiết lỗi

