namespace SportclubAPI.Models;

public class Training
{
    public int Id { get; set; }

    public int TeamId { get; set; }

    public int CoachId { get; set; }

    public int FaciliteitId { get; set; }

    /// <summary>Starttijdstip, opgeslagen in UTC.</summary>
    public DateTime Start { get; set; }

    /// <summary>Eindtijdstip, opgeslagen in UTC.</summary>
    public DateTime Einde { get; set; }

    public int Capaciteit { get; set; }

    public Trainingsstatus Status { get; set; }

    public Team? Team { get; set; } = null!;

    public Coach? Coach { get; set; } = null!;

    public Faciliteit? Faciliteit { get; set; } = null!;

    public ICollection<Trainingsdeelname>? Trainingsdeelnames { get; set; } = new List<Trainingsdeelname>();
}
