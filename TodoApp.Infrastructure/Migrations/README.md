# EF Core migrations

Chạy lệnh sau tại thư mục gốc giải pháp khi đã cấu hình connection string:

```bash
dotnet ef migrations add InitialCreate -p TodoApp.Infrastructure -s TodoApp.API
dotnet ef database update -p TodoApp.Infrastructure -s TodoApp.API
```

Migrations sẽ được tạo trong thư mục này.

