namespace Wojak.Application.Dtos.Message;
public record PagedMessageDto 
(
    string content,
    int pageNum,
    int pageSize
);
