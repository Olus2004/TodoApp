using TodoApp.Application.ViewModels;

namespace TodoApp.API.Services;

public interface IAttachmentService
{
    Task<IEnumerable<AttachmentResponse>> GetByTaskIdAsync(int taskId, CancellationToken cancellationToken = default);
    Task<AttachmentResponse?> UploadAsync(int taskId, int uploadedBy, IFormFile file, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int attachmentId, CancellationToken cancellationToken = default);
    Task<(byte[] fileBytes, string fileName, string contentType)?> DownloadAsync(int attachmentId, CancellationToken cancellationToken = default);
}


