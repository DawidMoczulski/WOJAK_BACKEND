using Wojak.Domain.Entities;

namespace Wojak.Infrastructure.Repositories.Friend;
public interface IUserFriendRepository
{
    Task<UserFriend> AddAsync(UserFriend userFriend);
    Task<bool> ContainsAnyAsync(User user);
    Task<bool> AddToFriendListAsync(UserFriend userFriend, User user, User friend);

    Task<bool> DeleteAnyAsync(User user,  User friend);
    Task<List<User>> GetAllFriends(User user);
    Task<bool> ContainsAnyAsync(User user, User Friend);
}
