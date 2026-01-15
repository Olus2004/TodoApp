using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApp.Application.Services;
using TodoApp.Infrastructure.Data;

namespace TodoApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly IMessageService _messageService;
    private readonly ApplicationDbContext _db;

    public MessagesController(IMessageService messageService, ApplicationDbContext db)
    {
        _messageService = messageService;
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var messages = await (from msg in _db.DirectMessages
                              join sender in _db.Users on msg.SenderId equals sender.UserId
                              join receiver in _db.Users on msg.ReceiverId equals receiver.UserId
                              orderby msg.CreatedAt descending
                              select new
                              {
                                  msg.MessageId,
                                  msg.SenderId,
                                  SenderName = sender.Username,
                                  SenderFullName = sender.FullName,
                                  msg.ReceiverId,
                                  ReceiverName = receiver.Username,
                                  ReceiverFullName = receiver.FullName,
                                  msg.Content,
                                  msg.IsRead,
                                  msg.ReadAt,
                                  msg.CreatedAt
                              })
                              .ToListAsync();

        return Ok(messages);
    }

    [HttpGet("conversation")]
    public async Task<IActionResult> Conversation([FromQuery] int userId, [FromQuery] int otherUserId)
    {
        var messages = await _messageService.GetConversationAsync(userId, otherUserId);
        return Ok(messages);
    }

    [HttpPost]
    public async Task<IActionResult> Send([FromQuery] int senderId, [FromQuery] int receiverId, [FromBody] string content)
    {
        var msg = await _messageService.SendAsync(senderId, receiverId, content);
        return Ok(msg);
    }

    [HttpPost("{id:int}/read")]
    public async Task<IActionResult> MarkRead(int id)
    {
        await _messageService.MarkReadAsync(id);
        return NoContent();
    }
}

