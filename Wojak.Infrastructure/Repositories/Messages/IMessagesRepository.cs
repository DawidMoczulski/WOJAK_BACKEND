using Wojak.Domain.Entities;

namespace Wojak.Infrastructure.Repositories.Messages;
public interface IMessagesRepository
{
    public Task<Message> AddAsync(Message message);
    //public Task<IEnumerable<Message>> GetAllAsync();
    public Task<IEnumerable<Message>> GetAllMatchingAsync(string? searchPhrasem, int pageSize, int pageNumber, int conversationId);
    //public Task<IEnumerable<Message>> GetAllByUserIdAsync(string id);
    public Task<int> DeleteAsync(int id);
}