using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wojak.Application.Dtos.Conversation;
using Wojak.Application.Dtos.User;
using Wojak.Application.Services.Conversations;

namespace Wojak.Api.Controllers;
[Authorize]
[ApiController]
[Route("/api/conversations")]
public class ConversationsController(IConversationsService conversationsService) : ControllerBase
{
    [HttpGet("users/{userId}")]
    public async Task<ActionResult<IEnumerable<ConversationDto>>> GetAll([FromRoute] string userId)
    {
        var conversations = await conversationsService.GetAllAsync(userId);
        return Ok(conversations);
    }
    [HttpGet("{conversationId}")]
    public async Task<ActionResult<ConversationDto>> GetConversation([FromRoute] int conversationId)
    {
        var conversation = await conversationsService.GetByIdAsync(conversationId);
        return Ok(conversation);
    }
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateConversationDto dto)
    {
        var id = await conversationsService.AddAsync(dto);
        return CreatedAtAction(nameof(Create), new { id });
    }
    [HttpGet("{conversationId}/users")]
    public async Task<ActionResult<List<UserDto>>> GetUsers([FromRoute] int conversationId)
    {
        var users = await conversationsService.GetAllUsersAsync(conversationId);
        return Ok(users);
    }
    [HttpPost("{conversationId}/users")]
    public async Task<IActionResult> AddUser([FromRoute] int conversationId, [FromBody] AddUserToConversationRequest request)
    {
        await conversationsService.AddUserAsync(conversationId, request);
        return NoContent();
    }
    [HttpDelete("{conversationId}/users")]
    public async Task<IActionResult> Delete([FromRoute] int conversationId)
    {
        await conversationsService.DeleteUserAsync(conversationId);
        return Ok("User left the conversation");
    }
}
