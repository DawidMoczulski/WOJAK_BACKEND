namespace Wojak.Domain.Entities;
public sealed class FriendRequest
{
    public string SenderId { get; set; } = string.Empty;
    public string ReceiverId { get; set; } = string.Empty;
    public User Sender { get; set; } = default!;
    public User Receiver { get; set; } = default!;
}