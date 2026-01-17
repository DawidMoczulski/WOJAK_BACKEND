using Wojak.Application.Dtos.Conversation;
using Wojak.Application.Dtos.User;
namespace Wojak.Application.Services.Conversations;
public interface IConversationsService
{
    Task<IEnumerable<ConversationDto>> GetAllAsync(string userId);
    Task<int> AddAsync(CreateConversationDto dto);
    Task AddUserAsync(int conversationId, AddUserToConversationRequest request);
    Task DeleteUserAsync(int conversationId);
    Task<ConversationDto> GetByIdAsync(int id);
    Task<IEnumerable<UserDto>> GetAllUsersAsync(int conversationId);
}