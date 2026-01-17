using Microsoft.Extensions.Configuration;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.Net;

namespace Wojak.Application.Services.Sendgrid;

public sealed class SendgridService(IConfiguration configuration) : ISendgridService
{
    private const string senderEmail = "rytebloty@gmail.com";
    private const string senderName = "WojakTeam";
    private const string receiverName = "New User";
    private const string subject = "Registration code";

    public async Task<Response> SendConfirmationEmailAsync(string receiverEmail, string userId, string token)
    {

        var encodedToken = WebUtility.UrlEncode(token);
        var confirmationLink = $"https://wojak-hbhdh4dgcaayb3eg.polandcentral-01.azurewebsites.net/api/account/confirm?userId={userId}&token={encodedToken}";
        var plainTextContent = $"Use this link to confirm your email:\n{confirmationLink}";
        var htmlContent = $"<strong>{plainTextContent}</strong>";
        var apiKey = configuration["SendGrid:ApiKey"];
        var client = new SendGridClient(apiKey);
        var from = new EmailAddress(senderEmail, senderName);
        var to = new EmailAddress(receiverEmail, receiverName);
        var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);
        var response = await client.SendEmailAsync(msg);
        return response;
    }
}
