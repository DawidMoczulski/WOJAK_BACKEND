using Wojak.Application.Dtos.MessageRecipients;
using Wojak.Domain.Entities;

namespace Wojak.Application.Mapping;
public static class MessageRecipientMapping
{
    public static MessageRecipient ToEntity(this MessageRecipientDto dto, int messageId)
        => new MessageRecipient { EncryptedMessage = dto.EncryptedMessage, RecipientId = dto.RecipientId, MessageId = messageId };
}
