namespace SportclubAPI.Models;

public class Sport
{
    public int Id { get; set; }

    public string Naam { get; set; } = string.Empty;

    public string? Beschrijving { get; set; }

    public ICollection<Team>? Teams { get; set; } = new List<Team>();
}
