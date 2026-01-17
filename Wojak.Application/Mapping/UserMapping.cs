using Wojak.Application.Dtos.User;
using Wojak.Domain.Entities;

namespace Wojak.Application.Mapping;
internal static class UserMapping
{
    public static UserDto ToUserDto(this User user)
    {
        return new UserDto
        (
            user.Id,
            user.UserName,
            user.Email,
            user.PublicKey
        );
    }
    public static User ToEntity(this UserDto user)
    {
        return new User()
        {
            Id = user.Id,
            UserName = user.Username,
            Email = user.Email
        };
    }

    public static User ToEntity(this RegisterUserDto dto)
    {
        return new User()
        {
            Email = dto.Email,
            UserName = dto.UserName,
            PasswordHash = dto.Password

        };
    }
}
