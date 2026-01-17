using Wojak.Application.Dtos.SignalR;

namespace Wojak.Application.Services.SignalR;

public interface IConnectionService
{
    Task OnConnectionAsync(ConnectionDto dto);

    Task OnDisconnectionAsync(ConnectionDto dto);
}
