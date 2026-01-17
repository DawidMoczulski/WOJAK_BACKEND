using Wojak.Domain.Entities;

namespace Wojak.Infrastructure.Repositories.Conversations;
public interface IConversationsRepository
{
    Task<IEnumerable<Conversation>> GetAllAsync(string userId);
    Task<Conversation?> GetAsync(int id);
    Task<int> AddAsync(Conversation conversation);
    Task RemoveAsync(int conversationId);
    Task SaveAsync();
}