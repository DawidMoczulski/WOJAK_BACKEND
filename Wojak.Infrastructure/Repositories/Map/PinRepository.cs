using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wojak.Domain.Entities;
using Wojak.Infrastructure.Persistance;

namespace Wojak.Infrastructure.Repositories.Map;

public class PinRepository(AppDbContext dbContext) : IPinRepository
{
    public async Task AddPinAsync(Pins pin)
    {
        dbContext.Pins.Add(pin);
        await dbContext.SaveChangesAsync();
    }

    public async Task DeleteAllPinsAsync(Maps map, User user)
    {
        await dbContext.Pins.Where(
            m =>
            m.Map.Id == map.Id &&
            m.Map.User.Id.Equals(user.Id)
            ).ExecuteDeleteAsync();
        }

    public async Task DeletePinAsync(Pins pin)
    {
        dbContext.Remove(pin);
        await dbContext.SaveChangesAsync();
    }

    public async Task<IEnumerable<Pins>> FindAllPinsAsync(Maps map)
    {
        return await dbContext.Pins.Where(
            m => m.Map.Id == map.Id
            ).ToListAsync();
    }

    public async Task<Pins> FindById(int pinId)
    {
        return await dbContext.Pins.FirstAsync(
            m => m.Id == pinId
            );
    }

    
}
