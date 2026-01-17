using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wojak.Application.Dtos.Map;

public record ExtendedPinDto(
    double latitude,
    double longitude,
    string type,
    string description,
    Guid mapId
    );