using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Wojak.Application.Dtos.User;
using Wojak.Application.Services.Users;
using Wojak.Domain.Entities;
using Wojak.Domain.Exceptions;

namespace Wojak.Api.Controllers;
[ApiController]
[Route("/api/account")]
public class AccountController(SignInManager<User> signInManager, IUsersService usersService) : ControllerBase
{
    private const string emailConfirmedSuccessfully = "https://yellow-ground-0c96b4303.6.azurestaticapps.net/signin/confirmedEmail";
    private const string emailAlreadyConfirmed = "https://yellow-ground-0c96b4303.6.azurestaticapps.net/signin/alreadyConfirmedEmail";
    [HttpGet("check-auth")]
    public async Task<IActionResult> CheckAuth()
    {
        await usersService.CheckAuth();
        return Ok();
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserDto dto)
    {
        await usersService.LoginAsync(dto);
        return Ok(new { Message = "Login successful" });
    }
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return Ok(new { message = "Logged out" });
    }

    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserDto dto)
    {
        var result = await usersService.AddUser(dto);
        if (result!.IsSuccessStatusCode)
        {
            return Ok();
        }
        return BadRequest();
    }

    [HttpGet("confirm")]
    public async Task<IActionResult> Confirm([FromQuery] string userId, [FromQuery] string token)
    {
        try
        {
            await usersService.ConfirmUserEmailAsync(userId, token);
            return Redirect(emailConfirmedSuccessfully);
        }
        catch (AlreadyDoneException)
        {
            return Redirect(emailAlreadyConfirmed);
        }
    }
    [HttpPost("resendConfirmationEmail/{email}")]
    public async Task<IActionResult> ResendConfirmation([FromRoute] string email)
    {
        var response = await usersService.SendConfirmation(email);
        if (response.IsSuccessStatusCode)
        {
            return Ok();
        }
        return BadRequest();
    }

}