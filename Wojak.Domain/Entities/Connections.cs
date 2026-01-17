namespace Wojak.Domain.Entities;
public sealed class Connections
{
    public int Id { get; set; }
    //public string UserId { get; set; } = string.Empty;
    //public User User { get; set; } = default!;
    public string SignalRConnectionId { get; set; } = string.Empty;
    public bool IsConnected { get; set; }
}
