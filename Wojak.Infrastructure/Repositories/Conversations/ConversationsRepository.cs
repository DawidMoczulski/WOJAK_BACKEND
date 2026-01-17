using Microsoft.EntityFrameworkCore;
using Wojak.Domain.Entities;
using Wojak.Infrastructure.Persistance;

namespace Wojak.Infrastructure.Repositories.Conversations;
public class ConversationsRepository(AppDbContext dbContext) : IConversationsRepository
{
    public async Task<IEnumerable<Conversation>> GetAllAsync(string userId)
    {
        var conversations = await dbContext.Conversations.Include(c => c.Users).Where(c => c.Users.Any(u => u.Id == userId)).ToListAsync();
        return conversations;
    }
    public async Task<int> AddAsync(Conversation conversation)
    {
        await dbContext.Conversations.AddAsync(conversation);
        await dbContext.SaveChangesAsync();
        return conversation.Id;
    }
    public async Task<Conversation?> GetAsync(int id)
    {
        return await dbContext.Conversations.Include(c => c.Users).Where(c => c.Id == id).FirstOrDefaultAsync();
    }

    public async Task SaveAsync()
    {
        await dbContext.SaveChangesAsync();
    }

    public async Task RemoveAsync(int conversationId)
    {
        await dbContext.Conversations.Where(c => c.Id == conversationId).ExecuteDeleteAsync();
    }
}
