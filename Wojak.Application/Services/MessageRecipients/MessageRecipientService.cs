using Microsoft.Extensions.Logging;
using Wojak.Application.Dtos.MessageRecipients;
using Wojak.Application.Mapping;
using Wojak.Domain.Entities;
using Wojak.Infrastructure.Repositories;

namespace Wojak.Application.Services.MessageRecipients;
public sealed class MessageRecipientService(IMessageRecipientRepository messageRecipientRepository, ILogger<MessageRecipientService> logger) : IMessageRecipientService
{
    public async Task<MessageRecipient> AddAsync(MessageRecipientDto dto, int messageId)
    {
        logger.LogInformation("Saving message recipient");
        var messageRecipient = dto.ToEntity(messageId);
        await messageRecipientRepository.AddAsync(messageRecipient);

        return messageRecipient;
    }
    public async Task SaveAsync()
    {
        await messageRecipientRepository.SaveChangesAsync();
    }
    public async Task AddRangeAsync(List<MessageRecipientDto> dto, int messageId)
    {
        logger.LogInformation("Saving message recipients");
        var recipients = dto.Select(x => x.ToEntity(messageId));
        await messageRecipientRepository.AddRangeAsync(recipients.ToList());
    }
}
