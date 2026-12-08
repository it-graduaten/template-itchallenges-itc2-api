namespace SportclubAPI.Models;

public class Teamlidmaatschap
{
    public int LidId { get; set; }

    public int TeamId { get; set; }

    /// <summary>De toetredingsdatum, volgens de lokale clubdatum.</summary>
    public DateOnly LidSinds { get; set; }

    public Lid? Lid { get; set; } = null!;

    public Team? Team { get; set; } = null!;
}
