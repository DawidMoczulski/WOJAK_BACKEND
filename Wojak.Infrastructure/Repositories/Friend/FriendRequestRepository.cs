using Microsoft.EntityFrameworkCore;
using Wojak.Domain.Entities;
using Wojak.Infrastructure.Persistance;

namespace Wojak.Infrastructure.Repositories.Friend;

public sealed class FriendRequestRepository(AppDbContext dbContext) : IFriendRequestRepository
{
    public async Task<IEnumerable<FriendRequest>> FindFriendRequestByUsersAsync(string senderId, string receiverId)
    {
        return await dbContext.FriendRequests.AsNoTracking()
            .Where(
                m => (
                m.SenderId.Equals(senderId) &&
                m.ReceiverId.Equals(receiverId)
                ) || (
                m.SenderId.Equals(receiverId) &&
                m.ReceiverId.Equals(senderId)
                )
            ).ToListAsync();
    }
    public async Task<IEnumerable<FriendRequest>> GetFriendRequestByReceiverIdAsync(string receiverId)
    {
        return await dbContext.FriendRequests.AsNoTracking()
            .Where(x => x.ReceiverId.Equals(receiverId))
            .Include(x => x.Sender)
            .ToListAsync();
    }

    public async Task<FriendRequest> AddAsync(FriendRequest friendRequest)
    {
        await dbContext.FriendRequests.AddAsync(friendRequest);
        await dbContext.SaveChangesAsync();

        return friendRequest;
    }

    public async Task<bool> DeleteAsync(string senderId, string receiverId)
    {
        return await dbContext.FriendRequests
           .Where(m => (
               m.SenderId.Equals(senderId) &&
               m.ReceiverId.Equals(receiverId)
               )
               ||
               (
               m.SenderId.Equals(receiverId) &&
               m.ReceiverId.Equals(senderId)
               ))
           .ExecuteDeleteAsync() > 0;

    }
}
