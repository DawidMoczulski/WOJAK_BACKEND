using Microsoft.AspNetCore.Identity;
using Wojak.Domain.Entities;

namespace Wojak.Application.UserManagerWraper;
public sealed class UserManagerWrapper(UserManager<User> userManager) : IUserManager
{
    public async Task<User?> FindByIdAsync(string userId)
    {
        return await userManager.FindByIdAsync(userId);
    }
}
