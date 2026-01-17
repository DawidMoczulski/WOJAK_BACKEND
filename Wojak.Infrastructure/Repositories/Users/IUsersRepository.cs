using Wojak.Domain.Entities;

namespace Wojak.Infrastructure.Repositories.Users;
public interface IUsersRepository
{
    Task<User?> GetByNameAsync(string userName);
    Task SaveAsync();
}