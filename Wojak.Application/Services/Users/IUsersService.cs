using SendGrid;
using Wojak.Application.Dtos.Friend;
using Wojak.Application.Dtos.Keys;
using Wojak.Application.Dtos.User;
using Wojak.Domain.Entities;

namespace Wojak.Application.Services.Users;
public interface IUsersService
{
    Task<UserDto?> GetUser();
    Task CheckAuth();
    Task LoginAsync(LoginUserDto dto);
    Task<bool> UpdateUserAsync(UpdateUserDto dto);
    Task<Response?> AddUser(RegisterUserDto dto);
    Task MakeFriendRequestAsync(FriendRequestDto dto);
    Task RemoveFriendAsync(FriendRequestDto dto);
    Task AcceptFriendAsync(User user, User acceptedFriend);
    Task ConfirmUserEmailAsync(string userId, string token);
    Task<Response> SendConfirmation(string email, User? user = null);
    Task RemoveFriendRequestAsync(FriendRequestDto dto);
    Task<IEnumerable<UserDto>> GetFriends();
    Task<IEnumerable<GetFriendRequestDto>> GetFriendRequestsAsync();
    Task SaveKeyAsync(SaveKeyDto dto);



}