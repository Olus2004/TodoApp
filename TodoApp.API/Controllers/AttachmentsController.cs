using Microsoft.AspNetCore.Mvc;
using TodoApp.API.Services;

namespace TodoApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AttachmentsController : ControllerBase
{
    private readonly IAttachmentService _attachmentService;

    public AttachmentsController(IAttachmentService attachmentService)
    {
        _attachmentService = attachmentService;
    }

    [HttpGet("task/{taskId:int}")]
    public async Task<IActionResult> GetByTaskId(int taskId)
    {
        var attachments = await _attachmentService.GetByTaskIdAsync(taskId);
        return Ok(attachments);
    }

    [HttpPost("task/{taskId:int}")]
    public async Task<IActionResult> Upload(int taskId, [FromQuery] int uploadedBy, IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest("File không được để trống");
        }

        // Giới hạn kích thước file (ví dụ: 10MB)
        const long maxFileSize = 10 * 1024 * 1024; // 10MB
        if (file.Length > maxFileSize)
        {
            return BadRequest("File quá lớn. Kích thước tối đa là 10MB");
        }

        var result = await _attachmentService.UploadAsync(taskId, uploadedBy, file);
        if (result == null)
        {
            return BadRequest("Không thể upload file. Vui lòng kiểm tra lại task ID.");
        }

        return Ok(result);
    }

    [HttpGet("{id:int}/download")]
    public async Task<IActionResult> Download(int id)
    {
        var result = await _attachmentService.DownloadAsync(id);
        if (result == null)
        {
            return NotFound("File không tồn tại");
        }

        var (fileBytes, fileName, contentType) = result.Value;
        return File(fileBytes, contentType, fileName);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _attachmentService.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound("File đính kèm không tồn tại");
        }

        return NoContent();
    }
}

