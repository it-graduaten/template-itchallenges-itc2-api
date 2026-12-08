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

    public Lidmaatschapsformule? Lidmaatschapsformule { get; set; } = null!;

    public ICollection<Teamlidmaatschap>? Teamlidmaatschappen { get; set; } = new List<Teamlidmaatschap>();

    public ICollection<Trainingsdeelname>? Trainingsdeelnames { get; set; } = new List<Trainingsdeelname>();

    public ICollection<Betaling>? Betalingen { get; set; } = new List<Betaling>();
}
