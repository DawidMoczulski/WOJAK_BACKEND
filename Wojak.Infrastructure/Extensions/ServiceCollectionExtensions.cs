using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Wojak.Infrastructure.Persistance;
using Wojak.Infrastructure.Repositories;
using Wojak.Infrastructure.Repositories.Conversations;
using Wojak.Infrastructure.Repositories.Messages;
using Wojak.Infrastructure.Repositories.SignalR;
using Wojak.Infrastructure.Repositories.Users;

namespace Wojak.Infrastructure.Extensions;
public static class ServiceCollectionExtensions
{
    public static void AddInfrastructure(this IServiceCollection service, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        service.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString)
            .EnableSensitiveDataLogging());

        service.AddScoped<IMessagesRepository, MessagesRepository>();
        service.AddScoped<IConversationsRepository, ConversationsRepository>();
        service.AddScoped<IUsersRepository, UsersRepository>();
        service.AddScoped<IConnectionRepository, ConnectionRepository>();
        service.AddScoped<IMessageRecipientRepository, MessageRecipientRepository>();

    }
}
