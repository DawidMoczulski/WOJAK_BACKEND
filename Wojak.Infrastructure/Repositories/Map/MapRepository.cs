using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wojak.Domain.Entities;
using Wojak.Infrastructure.Persistance;

namespace Wojak.Infrastructure.Repositories.Map;

public class MapRepository(AppDbContext dbContext) : IMapRepository
{
    public async Task AddMapAsync(Maps maps)
    {
        await dbContext.Maps.AddAsync(maps);
        await dbContext.SaveChangesAsync();
    }

    public async Task<bool> CheckMapByNameAsync(User user, string name)
    {
        return await dbContext.Maps
            .AsNoTracking()
            .AnyAsync(m =>
                m.User.Id.Equals(user.Id) &&
                m.Name == name);
    }

    public async Task DeleteAsync(Maps map)
    {
        
        dbContext.Maps.Remove(map);
        await dbContext.SaveChangesAsync();
    }

    public async Task<Maps> FindByIdAsync(Guid id)
    {
        return await dbContext.Maps
            .FirstAsync(
                m => m.Id == id
            );
    }

    public async Task<Maps> FindByNameAndUserAsync(Guid user, string name)
    {
        return await dbContext.Maps
            .AsNoTracking()
            .FirstAsync(
                m => m.UserId.Equals(user) &&
                m.Name == name
            );
    }

    public async Task<IEnumerable<Maps>> FindAllByUserIdAsync(User user)
    {
        return await dbContext.Maps.Where(
            m => m.User.Id.Equals(user.Id)
            ).ToListAsync();

    }

    
}
