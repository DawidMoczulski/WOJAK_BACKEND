using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wojak.Application.Dtos.Map;

public record SimpleMapDto(
    Guid id,
    string name,
    string description
    );
