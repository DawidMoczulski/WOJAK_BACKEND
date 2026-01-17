namespace Wojak.Application.Dtos.Message;
public sealed record ReceiveMessageDto(
    int Id,
    string SenderId,
    DateTime Timestamp,
    string EncryptedMessage
);
