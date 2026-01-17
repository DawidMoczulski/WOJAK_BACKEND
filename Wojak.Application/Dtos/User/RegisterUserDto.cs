namespace Wojak.Application.Dtos.User;

public record RegisterUserDto
(
    string Email,
    string Password,
    string UserName
);