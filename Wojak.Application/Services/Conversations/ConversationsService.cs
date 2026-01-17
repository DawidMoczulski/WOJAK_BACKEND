using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using Wojak.Application.Dtos.Conversation;
using Wojak.Application.Dtos.User;
using Wojak.Application.Mapping;
using Wojak.Application.UserState;
using Wojak.Domain.Entities;
using Wojak.Domain.Exceptions;
using Wojak.Infrastructure.Repositories.Conversations;

namespace Wojak.Application.Services.Conversations;
public class ConversationsService(IConversationsRepository conversationsRepository,
    UserManager<User> userManager,
    IUserContext userContext,
    ILogger<ConversationsService> logger) : IConversationsService
{
    public async Task<IEnumerable<ConversationDto>> GetAllAsync(string UserId)
    {
        var conversations = await conversationsRepository.GetAllAsync(UserId);
        var dtos = conversations.Select(c => c.ToDto());
        return dtos;
    }

    public async Task<int> AddAsync(CreateConversationDto dto)
    {
        logger.LogInformation($"Creating new conversation by user {dto.UserId}");
        var user = await userManager.FindByIdAsync(dto.UserId);
        if (user is null)
        {
            throw new NotFoundException($"User with id {dto.UserId} not found!");
        }
        var conversation = dto.ToEntity();
        conversation.Users.Add(user);
        user.Conversations.Add(conversation);
        return await conversationsRepository.AddAsync(conversation);
    }

    public async Task AddUserAsync(int conversationId, AddUserToConversationRequest request)
    {
        logger.LogInformation($"Adding user with id {request.UserId} to conversation {conversationId}");
        var conversation = await conversationsRepository.GetAsync(conversationId);
        if (conversation is null)
        {
            throw new NotFoundException($"Conversation with id {conversationId} not found!");
        }
        var user = await userManager.FindByIdAsync(request.UserId);
        if (user is null)
        {
            throw new NotFoundException($"User with id {request.UserId} not found");
        }
        if (conversation.Users.Any(u => u.Id == request.UserId))
        {
            throw new AlreadyDoneException($"User with id {request.UserId} is already member of this conversation");
        }
        conversation.Users.Add(user);
        user.Conversations.Add(conversation);
        await conversationsRepository.SaveAsync();
    }

    public async Task DeleteUserAsync(int conversationId)
    {
        var currentUser = userContext.GetCurrentUser();
        if (currentUser is null)
        {
            throw new UnauthorizedException($"User context is null");
        }
        logger.LogInformation($"Deleting user {currentUser.Id} from conversation {conversationId}");

        var conversation = await conversationsRepository.GetAsync(conversationId);
        if (conversation is null)
        {
            throw new NotFoundException($"Conversation {conversationId} doesn't exist");
        }

        var user = await userManager.FindByIdAsync(currentUser.Id);
        if (user is null)
        {
            throw new Exception("Logged in user is not in the database!");
        }

        user.Conversations.Remove(conversation);
        conversation.Users.Remove(user);
        if (conversation.Users.Count == 0)
        {
            await conversationsRepository.RemoveAsync(conversationId);
            return;
        }

        await conversationsRepository.SaveAsync();

    }

    public async Task<ConversationDto> GetByIdAsync(int id)
    {
        logger.LogInformation($"Getting conversation with id {id}");
        var conversation = await conversationsRepository.GetAsync(id);
        if (conversation is null)
        {
            throw new NotFoundException($"Conversation with id {id} not found!");
        }
        return conversation.ToDto();
    }

    public async Task<IEnumerable<UserDto>> GetAllUsersAsync(int conversationId)
    {
        logger.LogInformation($"Getting all users from conversation with id {conversationId}");
        var conversation = await conversationsRepository.GetAsync(conversationId);
        if (conversation is null)
        {
            throw new NotFoundException($"Conversation with id {conversationId} not found!");
        }
        return conversation.Users.Select(user => user.ToUserDto());

    }
}