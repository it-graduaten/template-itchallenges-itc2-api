namespace SportclubAPI.Models;

public class Trainingsdeelname
{
    public int TrainingId { get; set; }

    public int LidId { get; set; }

    /// <summary>Aanmeldingstijdstip, opgeslagen in UTC.</summary>
    public DateTime IngeschrevenOp { get; set; }

    public Inschrijfstatus Inschrijfstatus { get; set; }

    public Aanwezigheidsstatus Aanwezigheidsstatus { get; set; }

    public Training? Training { get; set; } = null!;

    public Lid? Lid { get; set; } = null!;
}
