using Wojak.Application.Dtos.Message;

namespace Wojak.Application.Hubs;
public interface IMessagesClient
{
    Task ReceiveMessage(ReceiveMessageDto dto);
}
