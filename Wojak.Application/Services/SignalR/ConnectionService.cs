using SendGrid.Helpers.Errors.Model;
using Wojak.Application.Dtos.SignalR;
using Wojak.Domain.Entities;
using Wojak.Infrastructure.Repositories.SignalR;

namespace Wojak.Application.Services.SignalR;

public class ConnectionService(
    IConnectionRepository connectionRepository
    ) : IConnectionService
{
    public async Task OnConnectionAsync(ConnectionDto dto)
    {
        if (dto.ConnectionId == null)
            throw new NotFoundException("Cannot connect to SignalR");


        var connect = new Connections();
        connect.SignalRConnectionId = dto.ConnectionId;



        await connectionRepository.AddConnectionAsync(connect);
    }

    public async Task OnDisconnectionAsync(ConnectionDto dto)
    {
        if (dto.ConnectionId == null)
            throw new NotFoundException("No connection to SignalR before");

        await connectionRepository.RemoveConnectionAsync(dto.ConnectionId);
    }
}
