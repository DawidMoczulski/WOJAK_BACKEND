using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Wojak.Application.UserState;

public interface IUserContext
{
    CurrentUser? GetCurrentUser();
}

public class UserContext(IHttpContextAccessor contextAccessor) : IUserContext
{
    public CurrentUser? GetCurrentUser()
    {
        var user = contextAccessor.HttpContext!.User;
        if (user is null)
        {
            throw new InvalidOperationException("User context is not present");
        }

        if (user.Identity is null || !user.Identity.IsAuthenticated)
        {
            return null;
        }

        var userId = user.FindFirst(c => c.Type == ClaimTypes.NameIdentifier)!.Value;
        var email = user.FindFirst(c => c.Type == ClaimTypes.Email)!.Value;
        var roles = user.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value);

        return new CurrentUser(userId, email, roles);

    }
}
