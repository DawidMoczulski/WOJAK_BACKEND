using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wojak.Domain.Entities;

namespace Wojak.Infrastructure.Repositories.Map;

public interface IMapRepository
{
    Task<bool> CheckMapByNameAsync(User user, string name);
    Task AddMapAsync(Maps maps);
    Task<Maps> FindByNameAndUserAsync(Guid user, string name);
    Task<Maps> FindByIdAsync(Guid id);
    Task DeleteAsync(Maps map);
    Task<IEnumerable<Maps>> FindAllByUserIdAsync(User user);
}
