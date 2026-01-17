using Wojak.Application.Dtos.MessageRecipients;
using Wojak.Domain.Entities;

namespace Wojak.Application.Services.MessageRecipients;
public interface IMessageRecipientService
{
    Task<MessageRecipient> AddAsync(MessageRecipientDto dto, int messageId);
    Task AddRangeAsync(List<MessageRecipientDto> dto, int messageId);
    Task SaveAsync();
}