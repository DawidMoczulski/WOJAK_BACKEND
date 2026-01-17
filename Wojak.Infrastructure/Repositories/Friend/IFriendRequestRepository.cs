using Wojak.Domain.Entities;


namespace Wojak.Infrastructure.Repositories.Friend;

public interface IFriendRequestRepository
{
    public Task<IEnumerable<FriendRequest>> FindFriendRequestByUsersAsync(string senderId, string receiverId);
    public Task<FriendRequest> AddAsync(FriendRequest friendRequest);
    public Task<bool> DeleteAsync(string senderId, string receiverId);
    public Task<IEnumerable<FriendRequest>> GetFriendRequestByReceiverIdAsync(string receiverId);
}
