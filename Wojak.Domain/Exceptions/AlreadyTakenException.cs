namespace Wojak.Domain.Exceptions;
public class AlreadyTakenException(string message) : Exception(message)
{
}
