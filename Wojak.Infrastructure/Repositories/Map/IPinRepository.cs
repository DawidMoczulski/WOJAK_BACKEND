using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wojak.Domain.Entities;

namespace Wojak.Infrastructure.Repositories.Map;

public interface IPinRepository
{
    Task DeleteAllPinsAsync(Maps map, User user);
    Task DeletePinAsync(Pins pin);
    Task<Pins> FindById(int pinId);
    Task<IEnumerable<Pins>> FindAllPinsAsync(Maps map);
    Task AddPinAsync(Pins pin);
}
