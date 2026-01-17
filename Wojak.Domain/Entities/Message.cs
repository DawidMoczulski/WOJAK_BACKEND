namespace Wojak.Domain.Entities;
public class Message
{
    public int Id { get; set; }
    public string SenderId { get; set; } = string.Empty;
    public User Sender { get; set; } = default!;
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public int ConversationId { get; set; }
    public Conversation Conversation { get; set; } = default!;

    public List<MessageRecipient> MessageRecipients = [];
}
