namespace Wojak.Domain.Entities;
public class Maps
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public User User { get; set; } = new User();
    public string UserId { get; set; } = string.Empty;
    public List<Pins> Pins { get; set; } = [];
}
