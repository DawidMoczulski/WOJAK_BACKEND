using Wojak.Application.Dtos.Message;
using Wojak.Application.Dtos.SignalR;
using Wojak.Domain.Entities;

namespace Wojak.Application.Mapping;
public static class MessageMapping
{
    public static ReceiveMessageDto ToReceiveMessageDto(this Message message, string encryptedMessage)
        => new(message.Id, message.SenderId, message.Timestamp, encryptedMessage);
    public static Message ToEntity(this SendMessageToChatDto dto)
        => new Message { ConversationId = dto.ConversationId, SenderId = dto.SenderId };

    //public static MessageDto ToDto(this Message message)
    //{
    //    MessageDto dto = new(message.Id, message.User.UserName!, message.Timestamp, message.Content);
    //    return dto;
    //}

    //public static Message ToEntity(this MessageDto dto)
    //{
    //    return new Message { Content = dto.content };

    //}


}
