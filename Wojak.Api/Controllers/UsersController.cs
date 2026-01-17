using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wojak.Application.Dtos.Friend;
using Wojak.Application.Dtos.Keys;
using Wojak.Application.Dtos.User;
using Wojak.Application.Services.Users;

namespace Wojak.Api.Controllers;
[ApiController]
[Route("/api/users")]
[Authorize]
public class UsersController(IUsersService usersService) : ControllerBase
{
    [HttpGet("current-user")]
    public async Task<ActionResult<UserDto?>> GetCurrentUser()
    {
        var userDto = await usersService.GetUser();
        if (userDto is null)
        {
            return NotFound();
        }

        return Ok(userDto);
    }

    [HttpPut("current-user")]
    public async Task<IActionResult> UpdateCurrentUser([FromBody] UpdateUserDto dto)
    {
        var isSucceded = await usersService.UpdateUserAsync(dto);
        if (isSucceded)
        {
            return NoContent();
        }

        return BadRequest();
    }
    [HttpGet("current-user/friend-requests")]
    public async Task<ActionResult<IEnumerable<GetFriendRequestDto>>> GetFriendRequests()
    {
        var dtos = await usersService.GetFriendRequestsAsync();
        return Ok(dtos);
    }

    [HttpPost("friend-request")]
    public async Task<IActionResult> RequestFriend([FromBody] FriendRequestDto dto)
    {
        var userDto = await usersService.GetUser();
        await usersService.MakeFriendRequestAsync(dto);

        return Ok();
    }

    [HttpPost("current-user/keys")]
    public async Task<IActionResult> SaveKey([FromBody] SaveKeyDto dto)
    {
        await usersService.SaveKeyAsync(dto);
        return Ok();
    }

    [HttpDelete("friend-delete")]
    public async Task<IActionResult> DeleteFriend([FromBody] FriendRequestDto dto)
    {
        await usersService.RemoveFriendAsync(dto);

        return Ok();
    }

    [HttpDelete("friend-request-delete")]
    public async Task<IActionResult> DeleteFriendRequest([FromBody] FriendRequestDto dto)
    {
        await usersService.RemoveFriendRequestAsync(dto);
        return Ok();
    }

    [HttpGet("user-all-friends")]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetAllFriends()
    {
        var friends = await usersService.GetFriends();
        return Ok(friends);
    }
}
