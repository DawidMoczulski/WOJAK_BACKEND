using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wojak.Application.Dtos.Map;
using Wojak.Application.Mapping;
using Wojak.Application.UserState;
using Wojak.Domain.Entities;
using Wojak.Domain.Exceptions;
using Wojak.Infrastructure.Repositories.Map;

namespace Wojak.Application.Services.Map;

public class MapService(
    IMapRepository mapRepository,
    IPinRepository pinRepository,
    UserManager<User> userManager,
    IUserContext userContext
    ) : IMapService
{
    public async Task<SimpleMapDto> CreateMapAsync(CreatedMapDto dto)
    {
        var currentUser = userContext.GetCurrentUser();

        if (currentUser == null)
            throw new UnauthorizedException("User is not authenticated!");

        var databaseUser = await userManager.FindByEmailAsync(currentUser.Email);

        if (databaseUser == null)
            throw new NotFoundException("Target not found");

        if (await mapRepository.CheckMapByNameAsync(databaseUser, dto.name))
            throw new AlreadyTakenException("User already have map with this name");

        var entity = dto.toEntity(databaseUser);

        await mapRepository.AddMapAsync(entity);

        //var returnedDto = await mapRepository.FindByNameAndUserAsync(databaseUser, dto.name);



        return entity.toDto();
    }

    public async Task DeleteMapAsync(TakeMapDto dto)
    {
        var currentUser = userContext.GetCurrentUser();

        if (currentUser == null)
            throw new UnauthorizedException("User is not authenticated!");

        var databaseUser = await userManager.FindByEmailAsync(currentUser.Email);

        if (databaseUser == null)
            throw new NotFoundException("Target not found");

        var map = await mapRepository.FindByIdAsync(dto.mapId);


        if (map.User.Id != databaseUser.Id)
            throw new UnauthorizedException("User is not allowed to delete this map");

        await pinRepository.DeleteAllPinsAsync(map, databaseUser);
        await mapRepository.DeleteAsync(map);

    }

    public async Task DeletePinAsync(TakePinDto dto)
    {
        var currentUser = userContext.GetCurrentUser();

        if (currentUser == null)
            throw new UnauthorizedException("User is not authenticated!");

        var databaseUser = await userManager.FindByEmailAsync(currentUser.Email);

        if (databaseUser == null)
            throw new NotFoundException("Target not found");

        var pin = await pinRepository.FindById(dto.pinId);

        if (pin.Map.User.Id != databaseUser.Id)
            throw new UnauthorizedException("User is not allowed to delete this pin");

        await pinRepository.DeletePinAsync(pin);
    }

    public async Task<IEnumerable<SimpleMapDto>> GetMapsAsync()
    {
        var currentUser = userContext.GetCurrentUser();

        if (currentUser == null)
            throw new UnauthorizedException("User is not authenticated!");

        var databaseUser = await userManager.FindByEmailAsync(currentUser.Email);

        if (databaseUser == null)
            throw new NotFoundException("Target not found");
        
        var maps = await mapRepository.FindAllByUserIdAsync(databaseUser);

        return maps.Select(m =>
            m.toDto()
        );
    }

    public async Task<IEnumerable<PinDto>> LoadMapAsync(string mapId)
    {
        var user = userContext.GetCurrentUser();

        if (user == null)
            throw new UnauthorizedException("User is not authenticated!");


        if (!Guid.TryParse(mapId, out Guid realmapId))
        {
            throw new WrongInputException("Id cannot be parsed");
        }


        var map = await mapRepository.FindByIdAsync(realmapId);

        if (map == null)
            throw new WrongInputException("Wrong map id");
        
        //if (map.UserId != user.Id)
        //    throw new UnauthorizedAccessException("Unauthorized map access");

        var pins = await pinRepository.FindAllPinsAsync(map);

        return pins.Select(
            m => m.toDto()
            );
    }

    public async Task<TakePinDto> SavePinAsync(ExtendedPinDto dto)
    {

        var currentUser = userContext.GetCurrentUser();

        if (currentUser == null)
            throw new UnauthorizedException("User is not authenticated!");

        var databaseUser = await userManager.FindByEmailAsync(currentUser.Email);

        if (databaseUser == null)
            throw new NotFoundException("Target not found");

        var map = await mapRepository.FindByIdAsync(dto.mapId);

        if (map.User.Id != databaseUser.Id)
            throw new UnauthorizedException("User is not allowed to save to this map");

        var pin = dto.toEntity(map);

        await pinRepository.AddPinAsync(pin);

        return new TakePinDto(pin.Id);
    }
}
