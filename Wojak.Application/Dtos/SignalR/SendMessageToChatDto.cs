using Wojak.Application.Dtos.MessageRecipients;

namespace Wojak.Application.Dtos.SignalR;
public record SendMessageToChatDto(string SenderId, int ConversationId, List<MessageRecipientDto> MessageRecipients);
