namespace SportclubAPI.Models;

public class Lid
{
    public int Id { get; set; }

    public string Naam { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public int FormuleId { get; set; }

    /// <summary>De eerste geldige kalenderdag, volgens de lokale clubdatum.</summary>
    public DateOnly GeldigVanaf { get; set; }

    /// <summary>De laatste geldige kalenderdag, volgens de lokale clubdatum.</summary>
    public DateOnly GeldigTot { get; set; }
}
