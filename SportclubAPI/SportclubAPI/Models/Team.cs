namespace SportclubAPI.Models;

public class Team
{
    public int Id { get; set; }

    public string Naam { get; set; } = string.Empty;

    public int SportId { get; set; }

    public int CoachId { get; set; }

    public Sport Sport { get; set; } = null!;

    public Coach Coach { get; set; } = null!;

    public ICollection<Teamlidmaatschap>? Teamlidmaatschappen { get; set; } = new List<Teamlidmaatschap>();

    public ICollection<Training>? Trainingen { get; set; } = new List<Training>();
}
