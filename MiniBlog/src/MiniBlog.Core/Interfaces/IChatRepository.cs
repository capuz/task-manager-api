using MiniBlog.Core.Entities;

namespace MiniBlog.Core.Interfaces;

public interface IChatRepository
{
    Task<IEnumerable<ChatMessage>> GetRecentMessagesAsync(int count = 50);
    Task<ChatMessage> AddMessageAsync(ChatMessage message);
}
