using Wojak.Domain.Entities;

namespace Wojak.Application.UserManagerWraper;
public interface IUserManager
{
    Task<User?> FindByIdAsync(string userId);
}
