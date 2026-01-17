namespace Wojak.Application.Dtos.Conversation;
public record CreateConversationDto
(
    string UserId,
    string Name,
    string? Description
);
