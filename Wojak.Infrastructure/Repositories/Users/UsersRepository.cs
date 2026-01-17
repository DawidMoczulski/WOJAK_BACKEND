using Microsoft.EntityFrameworkCore;
using Wojak.Domain.Entities;
using Wojak.Infrastructure.Persistance;

namespace Wojak.Infrastructure.Repositories.Users;
public class UsersRepository(AppDbContext dbContext) : IUsersRepository
{
    public async Task<User?> GetByNameAsync(string userName)
    {
        return await dbContext.Users.Where(u => u.UserName == userName).SingleOrDefaultAsync();
    }

    public async Task SaveAsync()
    {
        await dbContext.SaveChangesAsync();
    }
}
