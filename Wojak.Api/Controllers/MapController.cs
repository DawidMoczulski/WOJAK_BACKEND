using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Wojak.Application.Dtos.Map;
using Wojak.Application.Services.Map;
using Wojak.Application.Services.Users;

namespace Wojak.Api.Controllers;

[Authorize]
[Route("api/map")]
[ApiController]
public class MapController(IMapService mapService) : ControllerBase
{
    [HttpPost("create-map")]
    public async Task<ActionResult<SimpleMapDto>> CreateMap([FromBody] CreatedMapDto dto)
    {
        var createdMap = await mapService.CreateMapAsync(dto);

        return Ok(createdMap);
    }

    [HttpPost("save-pin")]
    public async Task<ActionResult<TakePinDto>> SavePin([FromBody] ExtendedPinDto dto)
    {
        var pinId = await mapService.SavePinAsync(dto);

        return Ok(pinId);
    }

    [HttpGet("${mapId}")]
    public async Task<ActionResult<IEnumerable<PinDto>>> LoadMap([FromRoute] string mapId)
    {
        var pins = await mapService.LoadMapAsync(mapId);

        return Ok(pins);
    }

    [HttpGet("get-maps")]
    public async Task<ActionResult<IEnumerable<SimpleMapDto>>> GetMaps()
    {
        var maps = await mapService.GetMapsAsync();
        
        return Ok(maps);
    }

    [HttpDelete("delete-map")]
    public async Task<IActionResult> DeleteMap([FromBody] TakeMapDto dto)
    {
        await mapService.DeleteMapAsync(dto);

        return Ok();
    }

    [HttpDelete("delete-pin")]
    public async Task<IActionResult> DeletePin([FromBody] TakePinDto dto)
    {
        await mapService.DeletePinAsync(dto);
        return Ok();
    }
}
