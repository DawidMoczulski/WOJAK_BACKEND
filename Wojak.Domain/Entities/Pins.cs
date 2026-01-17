namespace Wojak.Domain.Entities;
public class Pins
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public double Latitude { get; set; } = 0;
    public double Longitude { get; set; } = 0;
    public string Description { get; set; } = string.Empty;
    public Maps Map { get; set; } = new Maps();
}
