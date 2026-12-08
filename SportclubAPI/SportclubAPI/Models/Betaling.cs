namespace SportclubAPI.Models;

public class Betaling
{
    public int Id { get; set; }

    public int LidId { get; set; }

    public int FormuleId { get; set; }

    public decimal Bedrag { get; set; }

    /// <summary>Betaaltijdstip, opgeslagen in UTC.</summary>
    public DateTime BetaaldOp { get; set; }

    public string Referentie { get; set; } = string.Empty;

    public Lid? Lid { get; set; } = null!;

    public Lidmaatschapsformule? Formule { get; set; } = null!;
}
