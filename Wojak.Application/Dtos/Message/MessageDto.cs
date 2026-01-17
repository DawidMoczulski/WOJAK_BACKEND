namespace Wojak.Application.Dtos.Message;
public record MessageDto
(
    int id,
    string username,
    DateTime timestamp,
    string content
);
