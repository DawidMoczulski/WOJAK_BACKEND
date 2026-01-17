using Wojak.Application.Dtos.Conversation;
using Wojak.Domain.Entities;

namespace Wojak.Application.Mapping;

public static class ConversationsMapping
{
    public static ConversationDto ToDto(this Conversation conversation)
    {
        return new ConversationDto(conversation.Id, conversation.Name, conversation.Description);
    }
    public static Conversation ToEntity(this CreateConversationDto dto)
    {
        return new Conversation { Users = [], Name = dto.Name, Description = dto.Description };
    }

}
