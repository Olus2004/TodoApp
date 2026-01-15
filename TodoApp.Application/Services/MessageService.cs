using Microsoft.EntityFrameworkCore;
using TodoApp.Core.Models;
using TodoApp.Infrastructure.Data;

namespace TodoApp.Application.Services;

public class MessageService : IMessageService
{
    private readonly ApplicationDbContext _db;

    public MessageService(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<DirectMessage>> GetAllMessagesAsync(CancellationToken cancellationToken = default)
    {
        return await _db.DirectMessages
            .OrderByDescending(m => m.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<DirectMessage>> GetConversationAsync(int userId, int otherUserId, CancellationToken cancellationToken = default)
    {
        return await _db.DirectMessages
            .Where(m => (m.SenderId == userId && m.ReceiverId == otherUserId) ||
                        (m.SenderId == otherUserId && m.ReceiverId == userId))
            .OrderByDescending(m => m.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<DirectMessage> SendAsync(int senderId, int receiverId, string content, CancellationToken cancellationToken = default)
    {
        var msg = new DirectMessage
        {
            SenderId = senderId,
            ReceiverId = receiverId,
            Content = content,
            CreatedAt = DateTime.UtcNow
        };
        _db.DirectMessages.Add(msg);
        await _db.SaveChangesAsync(cancellationToken);
        return msg;
    }

    public async Task MarkReadAsync(int messageId, CancellationToken cancellationToken = default)
    {
        var msg = await _db.DirectMessages.FirstOrDefaultAsync(m => m.MessageId == messageId, cancellationToken);
        if (msg is null) return;
        msg.IsRead = true;
        msg.ReadAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(cancellationToken);
    }
}

