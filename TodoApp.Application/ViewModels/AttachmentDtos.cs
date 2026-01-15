namespace TodoApp.Application.ViewModels;

public record AttachmentResponse(
    int AttachmentId,
    int TaskId,
    string FileName,
    string FilePath,
    int? FileSize,
    string? FileType,
    int UploadedBy,
    DateTime UploadedAt);


