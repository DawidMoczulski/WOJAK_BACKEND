using SendGrid;

namespace Wojak.Application.Services.Sendgrid;
public interface ISendgridService
{
    Task<Response> SendConfirmationEmailAsync(string receiverEmail, string userId, string token);
}