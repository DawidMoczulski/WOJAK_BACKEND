namespace Wojak.Application.Dtos.Message;
public record GetAllMessagesQuery
(
    string? SearchPhrase,
    int PageNumber,
    int PageSize

);