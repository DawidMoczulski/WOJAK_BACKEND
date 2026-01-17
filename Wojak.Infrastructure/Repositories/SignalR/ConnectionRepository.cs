using Microsoft.EntityFrameworkCore;
using Wojak.Domain.Entities;
using Wojak.Infrastructure.Persistance;

namespace Wojak.Infrastructure.Repositories.SignalR;

public class ConnectionRepository(AppDbContext dbContext) : IConnectionRepository
{
    public async Task AddConnectionAsync(Connections connection)
    {
        await dbContext.Connections.AddAsync(connection);
        await dbContext.SaveChangesAsync();
    }

    public async Task<bool> RemoveConnectionAsync(string connectionId)
    {
        return await dbContext.Connections
            .Where(
                m => m.SignalRConnectionId == connectionId
            ).ExecuteDeleteAsync() > 0;
    }
}
