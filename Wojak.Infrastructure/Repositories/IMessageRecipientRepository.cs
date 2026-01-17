using Wojak.Domain.Entities;

namespace Wojak.Infrastructure.Repositories;
public interface IMessageRecipientRepository
{
    Task<MessageRecipient> AddAsync(MessageRecipient messageRecipient);
    Task AddRangeAsync(IEnumerable<MessageRecipient> messageRecipients);
    Task SaveChangesAsync();
}