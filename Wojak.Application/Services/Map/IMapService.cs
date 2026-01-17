using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wojak.Application.Dtos.Map;

namespace Wojak.Application.Services.Map;

public interface IMapService
{
    Task<SimpleMapDto> CreateMapAsync(CreatedMapDto dto);
    Task<TakePinDto> SavePinAsync(ExtendedPinDto dto);
    Task<IEnumerable<SimpleMapDto>> GetMapsAsync();
    Task DeleteMapAsync(TakeMapDto dto);
    Task DeletePinAsync(TakePinDto dto);
    Task<IEnumerable<PinDto>> LoadMapAsync(string mapId);
}
