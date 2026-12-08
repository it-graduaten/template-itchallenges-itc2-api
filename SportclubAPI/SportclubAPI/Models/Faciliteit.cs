namespace SportclubAPI.Models;

public class Faciliteit
{
    public int Id { get; set; }

    public string Naam { get; set; } = string.Empty;

    public string Locatie { get; set; } = string.Empty;

    public int Capaciteit { get; set; }

    public ICollection<Training>? Trainingen { get; set; } = new List<Training>();
}
