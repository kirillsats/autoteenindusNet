namespace AutoteenindusNet.Models;

public class Service
{
    public int Id { get; set; }

    // Nimi
    public string Name { get; set; } = string.Empty;

    // Kirjeldus
    public string? Description { get; set; }

    // Hind eurodes
    public decimal Price { get; set; }

    // Kestvus minutites
    public int DurationMinutes { get; set; }
}
