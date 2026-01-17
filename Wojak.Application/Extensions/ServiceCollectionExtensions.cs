using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using Wojak.Application.Services.Conversations;
using Wojak.Application.Services.MessageRecipients;
using Wojak.Application.Services.Messages;
using Wojak.Application.Services.Sendgrid;
using Wojak.Application.Services.SignalR;
using Wojak.Application.Services.Users;
using Wojak.Application.UserManagerWraper;
using Wojak.Application.UserState;

namespace Wojak.Application.Extensions;
public static class ServiceCollectionExtensions
{
    public static void AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(ServiceCollectionExtensions).Assembly;
        services.AddScoped<IUserContext, UserContext>();
        services.AddScoped<IMessagesService, MessagesService>();
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<ISendgridService, SendgridService>();
        services.AddScoped<IConversationsService, ConversationsService>();
        services.AddScoped<IConnectionService, ConnectionService>();
        services.AddScoped<IUserManager, UserManagerWrapper>();
        services.AddScoped<IMessageRecipientService, MessageRecipientService>();
        services.AddValidatorsFromAssembly(assembly)
            .AddFluentValidationAutoValidation();
    }
}
