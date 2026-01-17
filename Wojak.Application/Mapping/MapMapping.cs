using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Wojak.Application.Dtos.Map;
using Wojak.Domain.Entities;

namespace Wojak.Application.Mapping;

public static class MapMapping
{
    public static Maps toEntity(this CreatedMapDto maps, User user)
    {
        return new Maps()
        {
            Name = maps.name,
            Description = maps.description,
            UserId = user.Id,
            User = user
        };
    }

    public static SimpleMapDto toDto(this Maps maps)
    {
        return new SimpleMapDto(
            id: maps.Id,
            name: maps.Name,
            description: maps.Description       
            );
    }

    
}
