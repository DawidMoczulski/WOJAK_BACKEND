using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wojak.Application.Dtos.Map;
using Wojak.Application.Dtos.SignalR;
using Wojak.Domain.Entities;

namespace Wojak.Application.Mapping;

public static class PinMapping
{
    public static PinDto toDto(this Pins pin)
    {
        return new PinDto(
            pin.Id,
            pin.Latitude,
            pin.Longitude,
            pin.Type,
            pin.Description
            );

    }

    public static Pins toEntity(this ExtendedPinDto pin, Maps map)
    {
        return new Pins
        {
            Latitude = pin.latitude,
            Longitude = pin.longitude,
            Type = pin.type,
            Description = pin.description,
            Map = map
        };
    }
}
