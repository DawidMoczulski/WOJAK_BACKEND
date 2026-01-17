namespace Wojak.Domain.Entities;
public class MessageRecipient
{
    public long Id { get; set; }
    public string EncryptedMessage { get; set; } = string.Empty;
    public string RecipientId { get; set; } = string.Empty;
    public int MessageId { get; set; }
    public Message Message { get; set; } = default!;
}
