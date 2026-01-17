namespace Wojak.Domain.Entities;
public sealed class Conversation
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<User> Users { get; set; } = [];
    public List<Message> Messages { get; set; } = [];

}
