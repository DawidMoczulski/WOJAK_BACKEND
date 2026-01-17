using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wojak.Domain.Exceptions
{
    public class WrongInputException(string message) : Exception(message)
    {
    }
}
