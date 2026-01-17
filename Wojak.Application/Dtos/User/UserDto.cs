namespace Wojak.Application.Dtos.User;
public record UserDto
(
    string Id,
    string? Username,
    string? Email,
    string? PublicKey
);