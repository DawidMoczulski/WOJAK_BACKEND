using Microsoft.AspNetCore.SignalR;
using Wojak.Application.Dtos.Conversation;
using Wojak.Application.Dtos.SignalR;
using Wojak.Application.Mapping;
using Wojak.Application.Services.MessageRecipients;
using Wojak.Application.Services.Messages;
using Wojak.Application.Services.SignalR;

namespace Wojak.Application.Hubs;
public class ChatHub(
    IMessagesService messagesService,
    IMessageRecipientService messageRecipientService,
    IConnectionService connectionService) : Hub<IMessagesClient>
{
    public async Task SendMessageToChat(SendMessageToChatDto dto)
    {
        var message = await messagesService.AddAsync(dto);
        if (message is null)
        {
            throw new Exception("Failed to save a message");
        }

        await messageRecipientService.AddRangeAsync(dto.MessageRecipients.ToList(), message.Id);
        //var recipients = recipientsArray.ToList();

        //message.MessageRecipients = recipients;

        var recipients = dto.MessageRecipients;
        var sendMessageTasks = recipients.Select(recipient => Clients.Users(recipient.RecipientId).ReceiveMessage(message.ToReceiveMessageDto(recipient.EncryptedMessage)));

        await Task.WhenAll(sendMessageTasks);
    }

    public async Task JoinConversation(JoinConversationDto dto)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, dto.ConversationId);
    }

    public async Task LeaveConversation(ConversationDto dto)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, dto.Id.ToString());
    }

    public override async Task<Task> OnConnectedAsync()
    {
        await connectionService.OnConnectionAsync(new ConnectionDto(Context.ConnectionId));

        return base.OnConnectedAsync();
    }

    public override async Task<Task> OnDisconnectedAsync(Exception? exception)
    {
        await connectionService.OnDisconnectionAsync(new ConnectionDto(Context.ConnectionId));

        return base.OnDisconnectedAsync(exception);
    }

    public string GetConnectionId()
    {
        return Context.ConnectionId;

    }
}
