using Wojak.Domain.Entities;
using Wojak.Infrastructure.Persistance;

namespace Wojak.Infrastructure.Repositories;
public sealed class MessageRecipientRepository(AppDbContext dbContext) : IMessageRecipientRepository
{
    public async Task<MessageRecipient> AddAsync(MessageRecipient messageRecipient)
    {
        await dbContext.AddAsync(messageRecipient);
        return messageRecipient;
    }

    public async Task SaveChangesAsync()
    {
        await dbContext.SaveChangesAsync();
    }

    public async Task AddRangeAsync(IEnumerable<MessageRecipient> messageRecipients)
    {
        await dbContext.AddRangeAsync(messageRecipients);
        await dbContext.SaveChangesAsync();
    }
}
