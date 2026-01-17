using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wojak.Domain.Entities;

namespace Wojak.Infrastructure.Repositories.SignalR;

public interface IConnectionRepository
{
    public Task AddConnectionAsync(Connections connection);
    public Task<bool> RemoveConnectionAsync(string connectionId);
}
