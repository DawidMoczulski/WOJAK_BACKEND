namespace Wojak.Domain.Entities;
public class UserFriend
{
    public string UserId { get; set; } = string.Empty;
    public User User { get; set; } = new();
    public string FriendId { get; set; } = string.Empty;
    public User Friend { get; set; } = new();
}