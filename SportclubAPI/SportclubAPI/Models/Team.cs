namespace SportclubAPI.Models;

public class Team
{
    public int Id { get; set; }

    public string Naam { get; set; } = string.Empty;

    public int SportId { get; set; }

    public int CoachId { get; set; }
}
