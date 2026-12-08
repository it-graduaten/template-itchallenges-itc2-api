namespace SportclubAPI.Models;

public class Lidmaatschapsformule
{
    public int Id { get; set; }

    public string Naam { get; set; } = string.Empty;

    public decimal Prijs { get; set; }

    public int DuurInMaanden { get; set; }

    public ICollection<Lid> Leden { get; set; } = new List<Lid>();

    public ICollection<Betaling>? Betalingen { get; set; } = new List<Betaling>();
}
