using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wojak.Application.Dtos.Message;
using Wojak.Application.Services.Messages;
namespace Wojak.Api.Controllers;

[ApiController]
[Route("/api/conversations/{conversationId}/messages")]
[Authorize]
public class MessagesController(IMessagesService messagesService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ReceiveMessageDto>>> GetAll([FromQuery] GetAllMessagesQuery query, [FromRoute] int conversationId)

    {
        var messages = await messagesService.GetAllAsync(query, conversationId);
        return Ok(messages);
    }

    //[HttpGet("user-messages")]
    //public async Task<ActionResult<IEnumerable<MessageDto>>> GetMyMessages()
    //{
    //    var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

    //    if (string.IsNullOrEmpty(userId))
    //    {
    //        return Unauthorized();
    //    }

    //    var messages = await messagesService.GetCurrentUserMessages();

    //    return Ok(messages);
    //}

    [HttpDelete("user-messages/{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        await messagesService.DeleteAsync(id);
        return NoContent();
    }

}
