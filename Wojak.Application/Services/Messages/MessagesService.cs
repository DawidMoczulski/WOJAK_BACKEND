using Microsoft.Extensions.Logging;
using SendGrid.Helpers.Errors.Model;
using Wojak.Application.Dtos.Message;
using Wojak.Application.Dtos.SignalR;
using Wojak.Application.Mapping;
using Wojak.Application.UserManagerWraper;
using Wojak.Application.UserState;
using Wojak.Domain.Entities;
using Wojak.Infrastructure.Repositories.Messages;

namespace Wojak.Application.Services.Messages;

public class MessagesService(ILogger<MessagesService> logger,
    IMessagesRepository messagesRepository,
    IUserContext userContext,
    IUserManager userManager

    ) : IMessagesService
{
    public async Task<Message> AddAsync(SendMessageToChatDto dto)
    {
        logger.LogInformation("Adding new message");
        var message = dto.ToEntity();
        await messagesRepository.AddAsync(message);
        return message;
    }

    public async Task<IEnumerable<ReceiveMessageDto>> GetAllAsync(GetAllMessagesQuery query, int conversationId)
    {
        logger.LogInformation("Getting all matching messages");

        var currentUser = await GetCurrentUser();
        var messages = await messagesRepository.GetAllMatchingAsync(query.SearchPhrase, query.PageSize, query.PageNumber, conversationId);
        var dtos = new List<ReceiveMessageDto>();
        foreach (var message in messages)
        {
            var messageRecipient = message.MessageRecipients.FirstOrDefault(x => x.RecipientId == currentUser.Id);
            if (messageRecipient is null) continue;
            dtos.Add(message.ToReceiveMessageDto(messageRecipient.EncryptedMessage));
        }

        return dtos;
    }


    //public async Task<IEnumerable<MessageDto>> GetCurrentUserMessages()
    //{
    //    logger.LogInformation($"Getting all messages of user");

    //    var currentUser = userContext.GetCurrentUser();
    //    if (currentUser is null)
    //    {
    //        throw new Exception("User is not authenticated!");
    //    }

    //    var messages = await messagesRepository.GetAllByUserIdAsync(currentUser.Id);
    //    var dtos = messages.Select(message => message.ToDto());

    //    return dtos;
    //}

    public async Task DeleteAsync(int id)
    {
        logger.LogInformation($"Deleting message with id: {id}");
        var numRowsDeleted = await messagesRepository.DeleteAsync(id);
        if (numRowsDeleted == 0)
        {
            throw new NotFoundException($"Message with id: {id} not found!");
        }
        return;
    }

    private async Task<User> GetCurrentUser()
    {
        var currentUser = userContext.GetCurrentUser();
        if (currentUser is null)
        {
            throw new Exception("User not authorized!");
        }
        var user = await userManager.FindByIdAsync(currentUser.Id);
        if (user is null)
        {
            throw new Exception("User not in the database!");
        }
        return user;
    }
}
