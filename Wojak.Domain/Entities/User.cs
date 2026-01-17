using Microsoft.AspNetCore.Identity;

namespace Wojak.Domain.Entities;
public sealed class User : IdentityUser
{
    public List<Conversation> Conversations { get; set; } = [];
    public List<UserFriend> Friends { get; set; } = [];
    public List<Connections> Connections { get; set; } = [];
    public List<Maps> Maps { get; set; } = [];
    public List<Message> Messages { get; set; } = [];
    public string? PublicKey { get; set; }
}
