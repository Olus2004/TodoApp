using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;
using TodoApp.Application.ViewModels;
using TodoApp.Core.Models;
using TodoApp.Infrastructure.Data;

namespace TodoApp.API.Services;

public class AttachmentService : IAttachmentService
{
    private readonly ApplicationDbContext _db;
    private readonly IWebHostEnvironment _env;
    private readonly string _uploadsPath;

    public AttachmentService(ApplicationDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
        // Tạo thư mục Uploads trong thư mục gốc của API
        _uploadsPath = Path.Combine(_env.ContentRootPath, "Uploads");
        if (!Directory.Exists(_uploadsPath))
        {
            Directory.CreateDirectory(_uploadsPath);
        }
    }

    public async Task<IEnumerable<AttachmentResponse>> GetByTaskIdAsync(int taskId, CancellationToken cancellationToken = default)
    {
        var attachments = await _db.TodoAttachments
            .AsNoTracking()
            .Where(a => a.TaskId == taskId)
            .OrderByDescending(a => a.UploadedAt)
            .ToListAsync(cancellationToken);

        return attachments.Select(a => new AttachmentResponse(
            a.AttachmentId,
            a.TaskId,
            a.FileName,
            a.FilePath,
            a.FileSize,
            a.FileType,
            a.UploadedBy,
            a.UploadedAt
        ));
    }

    public async Task<AttachmentResponse?> UploadAsync(int taskId, int uploadedBy, IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0)
        {
            return null;
        }

        // Kiểm tra task có tồn tại không
        var taskExists = await _db.TodoTasks.AnyAsync(t => t.TaskId == taskId, cancellationToken);
        if (!taskExists)
        {
            return null;
        }

        // Tạo tên file unique để tránh trùng lặp
        var fileName = $"{Guid.NewGuid()}_{file.FileName}";
        var filePath = Path.Combine(_uploadsPath, fileName);

        // Lưu file vào thư mục
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream, cancellationToken);
        }

        // Lưu thông tin vào database
        var attachment = new TodoAttachment
        {
            TaskId = taskId,
            FileName = file.FileName,
            FilePath = fileName, // Lưu tên file, không lưu full path
            FileSize = (int)file.Length,
            FileType = file.ContentType,
            UploadedBy = uploadedBy,
            UploadedAt = DateTime.UtcNow
        };

        _db.TodoAttachments.Add(attachment);
        await _db.SaveChangesAsync(cancellationToken);

        return new AttachmentResponse(
            attachment.AttachmentId,
            attachment.TaskId,
            attachment.FileName,
            attachment.FilePath,
            attachment.FileSize,
            attachment.FileType,
            attachment.UploadedBy,
            attachment.UploadedAt
        );
    }

    public async Task<bool> DeleteAsync(int attachmentId, CancellationToken cancellationToken = default)
    {
        var attachment = await _db.TodoAttachments
            .FirstOrDefaultAsync(a => a.AttachmentId == attachmentId, cancellationToken);

        if (attachment == null)
        {
            return false;
        }

        // Xóa file vật lý
        var filePath = Path.Combine(_uploadsPath, attachment.FilePath);
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
        }

        // Xóa record trong database
        _db.TodoAttachments.Remove(attachment);
        await _db.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<(byte[] fileBytes, string fileName, string contentType)?> DownloadAsync(int attachmentId, CancellationToken cancellationToken = default)
    {
        var attachment = await _db.TodoAttachments
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.AttachmentId == attachmentId, cancellationToken);

        if (attachment == null)
        {
            return null;
        }

        var filePath = Path.Combine(_uploadsPath, attachment.FilePath);
        if (!File.Exists(filePath))
        {
            return null;
        }

        var fileBytes = await File.ReadAllBytesAsync(filePath, cancellationToken);
        return (fileBytes, attachment.FileName, attachment.FileType ?? "application/octet-stream");
    }
}


