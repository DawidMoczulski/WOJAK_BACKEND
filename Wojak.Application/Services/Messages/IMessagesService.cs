using Wojak.Application.Dtos.Message;
using Wojak.Application.Dtos.SignalR;
using Wojak.Domain.Entities;

namespace Wojak.Application.Services.Messages;
public interface IMessagesService
{
    Task<Message> AddAsync(SendMessageToChatDto dto);
    Task<IEnumerable<ReceiveMessageDto>> GetAllAsync(GetAllMessagesQuery query, int conversationId);
    //Task<IEnumerable<MessageDto>> GetCurrentUserMessages();
    Task DeleteAsync(int id);
}