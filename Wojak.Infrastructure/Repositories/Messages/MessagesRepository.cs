using Microsoft.EntityFrameworkCore;
using Wojak.Domain.Entities;
using Wojak.Infrastructure.Persistance;

namespace Wojak.Infrastructure.Repositories.Messages;
public sealed class MessagesRepository(AppDbContext dbContext) : IMessagesRepository
{
    public async Task<Message> AddAsync(Message message)
    {
        await dbContext.Messages.AddAsync(message);
        await dbContext.SaveChangesAsync();

        return message;
    }
    public async Task<IEnumerable<Message>> GetAllMatchingAsync(string? searchPhrase, int pageSize, int pageNumber, int conversationId)
    {
        var searchPhraseLower = searchPhrase?.ToLower();
        var result = await dbContext.Messages
            .Include(m => m.MessageRecipients)
            .OrderBy(m => m.Timestamp)
            .Where(m => m.ConversationId == conversationId)
            //.Where(m => searchPhraseLower == null || m.Content.ToLower().Contains(searchPhraseLower))
            //.Skip(pageSize * (pageNumber - 1))
            //.Take(pageSize)
            .ToListAsync();
        return result;
    }

    //public async Task<IEnumerable<Message>> GetAllAsync()
    //{
    //    return await dbContext.Messages.AsNoTracking()
    //        .ToListAsync();

    //}


    //public async Task<IEnumerable<Message>> GetAllByUserIdAsync(string id)
    //{
    //    return await dbContext.Messages.AsNoTracking()
    //        .Include(m => m.User)
    //        .Where(m => m.UserId == id)
    //        .ToListAsync();
    //}

    public async Task<int> DeleteAsync(int id)
    {
        var result = await dbContext.Messages.Where(m => m.Id == id).ExecuteDeleteAsync();
        return result;
    }
}
