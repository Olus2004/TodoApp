using TodoApp.Core.Models;

namespace TodoApp.Application.Services;

public interface IMessageService
{
    Task<IEnumerable<DirectMessage>> GetAllMessagesAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<DirectMessage>> GetConversationAsync(int userId, int otherUserId, CancellationToken cancellationToken = default);
    Task<DirectMessage> SendAsync(int senderId, int receiverId, string content, CancellationToken cancellationToken = default);
    Task MarkReadAsync(int messageId, CancellationToken cancellationToken = default);
}

