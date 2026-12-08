namespace SportclubAPI.Models;

public class Coach
{
    public int Id { get; set; }

    public string Naam { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public ICollection<Team>? Teams { get; set; } = new List<Team>();

    public ICollection<Training>? Trainingen { get; set; } = new List<Training>();
}
