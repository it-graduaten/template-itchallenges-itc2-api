using Microsoft.EntityFrameworkCore;
using SportclubAPI.Models;

namespace SportclubAPI;

public class SportclubAPIContext : DbContext
{
    public SportclubAPIContext(DbContextOptions<SportclubAPIContext> options)
        : base(options)
    {
    }

    public DbSet<Lid> Leden { get; set; } = null!;

    public DbSet<Sport> Sporten { get; set; } = null!;

    public DbSet<Team> Teams { get; set; } = null!;

    public DbSet<Coach> Coaches { get; set; } = null!;

    public DbSet<Teamlidmaatschap> Teamlidmaatschappen { get; set; } = null!;

    public DbSet<Faciliteit> Faciliteiten { get; set; } = null!;

    public DbSet<Training> Trainingen { get; set; } = null!;

    public DbSet<Trainingsdeelname> Trainingsdeelnames { get; set; } = null!;

    public DbSet<Lidmaatschapsformule> Lidmaatschapsformules { get; set; } = null!;

    public DbSet<Betaling> Betalingen { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Lid>(entity =>
        {
            entity.HasKey(lid => lid.Id);
            entity.Property(lid => lid.Naam).IsRequired();
            entity.Property(lid => lid.Email).IsRequired();

            entity.HasOne(lid => lid.Lidmaatschapsformule)
                .WithMany(formule => formule.Leden)
                .HasForeignKey(lid => lid.FormuleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasData(
                new Lid
                {
                    Id = 1,
                    Naam = "Noor de Vries",
                    Email = "noor.devries@example.com",
                    FormuleId = 1,
                    GeldigVanaf = new DateOnly(2026, 9, 1),
                    GeldigTot = new DateOnly(2027, 8, 31)
                },
                new Lid
                {
                    Id = 2,
                    Naam = "Daan Jansen",
                    Email = "daan.jansen@example.com",
                    FormuleId = 1,
                    GeldigVanaf = new DateOnly(2026, 9, 1),
                    GeldigTot = new DateOnly(2027, 8, 31)
                },
                new Lid
                {
                    Id = 3,
                    Naam = "Milan Bakker",
                    Email = "milan.bakker@example.com",
                    FormuleId = 1,
                    GeldigVanaf = new DateOnly(2026, 9, 1),
                    GeldigTot = new DateOnly(2027, 8, 31)
                },
                new Lid
                {
                    Id = 4,
                    Naam = "Sara Willems",
                    Email = "sara.willems@example.com",
                    FormuleId = 2,
                    GeldigVanaf = new DateOnly(2026, 8, 1),
                    GeldigTot = new DateOnly(2027, 7, 31)
                },
                new Lid
                {
                    Id = 5,
                    Naam = "Lotte Peeters",
                    Email = "lotte.peeters@example.com",
                    FormuleId = 2,
                    GeldigVanaf = new DateOnly(2026, 8, 1),
                    GeldigTot = new DateOnly(2027, 7, 31)
                },
                new Lid
                {
                    Id = 6,
                    Naam = "Amira Haddad",
                    Email = "amira.haddad@example.com",
                    FormuleId = 2,
                    GeldigVanaf = new DateOnly(2026, 9, 1),
                    GeldigTot = new DateOnly(2027, 8, 31)
                },
                new Lid
                {
                    Id = 7,
                    Naam = "Emma Visser",
                    Email = "emma.visser@example.com",
                    FormuleId = 2,
                    GeldigVanaf = new DateOnly(2026, 9, 1),
                    GeldigTot = new DateOnly(2027, 8, 31)
                });
        });

        modelBuilder.Entity<Sport>(entity =>
        {
            entity.HasKey(sport => sport.Id);
            entity.Property(sport => sport.Naam).IsRequired();
            entity.Property(sport => sport.Beschrijving).IsRequired(false);

            entity.HasData(
                new Sport
                {
                    Id = 1,
                    Naam = "Basketbal",
                    Beschrijving = "Jeugd- en seniorenteams trainen en spelen competitie."
                },
                new Sport
                {
                    Id = 2,
                    Naam = "Volleybal",
                    Beschrijving = "Seniorenteams trainen en spelen competitie."
                });
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(team => team.Id);
            entity.Property(team => team.Naam).IsRequired();

            entity.HasOne(team => team.Sport)
                .WithMany(sport => sport.Teams)
                .HasForeignKey(team => team.SportId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(team => team.Coach)
                .WithMany(coach => coach.Teams)
                .HasForeignKey(team => team.CoachId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasData(
                new Team { Id = 1, Naam = "Dames A", SportId = 1, CoachId = 1 },
                new Team { Id = 2, Naam = "Jongens U18", SportId = 1, CoachId = 2 },
                new Team { Id = 3, Naam = "Dames 1", SportId = 2, CoachId = 3 });
        });

        modelBuilder.Entity<Coach>(entity =>
        {
            entity.HasKey(coach => coach.Id);
            entity.Property(coach => coach.Naam).IsRequired();
            entity.Property(coach => coach.Email).IsRequired();

            entity.HasData(
                new Coach { Id = 1, Naam = "Iris van Dijk", Email = "iris.vandijk@example.com" },
                new Coach { Id = 2, Naam = "Thomas Bakker", Email = "thomas.bakker@example.com" },
                new Coach { Id = 3, Naam = "Fatima El Amrani", Email = "fatima.elamrani@example.com" });
        });

        modelBuilder.Entity<Teamlidmaatschap>(entity =>
        {
            entity.HasKey(lidmaatschap => new { lidmaatschap.LidId, lidmaatschap.TeamId });

            entity.HasOne(lidmaatschap => lidmaatschap.Lid)
                .WithMany(lid => lid.Teamlidmaatschappen)
                .HasForeignKey(lidmaatschap => lidmaatschap.LidId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(lidmaatschap => lidmaatschap.Team)
                .WithMany(team => team.Teamlidmaatschappen)
                .HasForeignKey(lidmaatschap => lidmaatschap.TeamId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasData(
                new Teamlidmaatschap { LidId = 1, TeamId = 2, LidSinds = new DateOnly(2026, 9, 1) },
                new Teamlidmaatschap { LidId = 2, TeamId = 2, LidSinds = new DateOnly(2026, 9, 1) },
                new Teamlidmaatschap { LidId = 3, TeamId = 2, LidSinds = new DateOnly(2026, 9, 1) },
                new Teamlidmaatschap { LidId = 4, TeamId = 1, LidSinds = new DateOnly(2026, 8, 1) },
                new Teamlidmaatschap { LidId = 4, TeamId = 3, LidSinds = new DateOnly(2026, 9, 15) },
                new Teamlidmaatschap { LidId = 5, TeamId = 1, LidSinds = new DateOnly(2026, 8, 1) },
                new Teamlidmaatschap { LidId = 6, TeamId = 3, LidSinds = new DateOnly(2026, 9, 1) },
                new Teamlidmaatschap { LidId = 7, TeamId = 3, LidSinds = new DateOnly(2026, 9, 1) });
        });

        modelBuilder.Entity<Faciliteit>(entity =>
        {
            entity.HasKey(faciliteit => faciliteit.Id);
            entity.Property(faciliteit => faciliteit.Naam).IsRequired();
            entity.Property(faciliteit => faciliteit.Locatie).IsRequired();

            entity.HasData(
                new Faciliteit
                {
                    Id = 1,
                    Naam = "Sporthal Noord - veld 1",
                    Locatie = "Sportcomplex Noord, basketbalveld 1",
                    Capaciteit = 24
                },
                new Faciliteit
                {
                    Id = 2,
                    Naam = "Sporthal Noord - zaal 2",
                    Locatie = "Sportcomplex Noord, zaal 2",
                    Capaciteit = 16
                },
                new Faciliteit
                {
                    Id = 3,
                    Naam = "Sporthal Zuid - veld A",
                    Locatie = "Sportcomplex Zuid, volleybalveld A",
                    Capaciteit = 20
                });
        });

        modelBuilder.Entity<Training>(entity =>
        {
            entity.HasKey(training => training.Id);

            entity.HasOne(training => training.Team)
                .WithMany(team => team.Trainingen)
                .HasForeignKey(training => training.TeamId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(training => training.Coach)
                .WithMany(coach => coach.Trainingen)
                .HasForeignKey(training => training.CoachId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(training => training.Faciliteit)
                .WithMany(faciliteit => faciliteit.Trainingen)
                .HasForeignKey(training => training.FaciliteitId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasData(
                new Training
                {
                    Id = 1,
                    TeamId = 1,
                    CoachId = 1,
                    FaciliteitId = 1,
                    Start = new DateTime(2026, 12, 2, 18, 0, 0, DateTimeKind.Utc),
                    Einde = new DateTime(2026, 12, 2, 19, 30, 0, DateTimeKind.Utc),
                    Capaciteit = 14,
                    Status = Trainingsstatus.Gepland
                },
                new Training
                {
                    Id = 2,
                    TeamId = 2,
                    CoachId = 2,
                    FaciliteitId = 2,
                    Start = new DateTime(2026, 12, 9, 16, 0, 0, DateTimeKind.Utc),
                    Einde = new DateTime(2026, 12, 9, 17, 30, 0, DateTimeKind.Utc),
                    Capaciteit = 2,
                    Status = Trainingsstatus.Gepland
                },
                new Training
                {
                    Id = 3,
                    TeamId = 3,
                    CoachId = 3,
                    FaciliteitId = 3,
                    Start = new DateTime(2026, 12, 10, 18, 0, 0, DateTimeKind.Utc),
                    Einde = new DateTime(2026, 12, 10, 19, 30, 0, DateTimeKind.Utc),
                    Capaciteit = 16,
                    Status = Trainingsstatus.Gepland
                },
                new Training
                {
                    Id = 4,
                    TeamId = 1,
                    CoachId = 2,
                    FaciliteitId = 1,
                    Start = new DateTime(2026, 12, 11, 17, 30, 0, DateTimeKind.Utc),
                    Einde = new DateTime(2026, 12, 11, 19, 0, 0, DateTimeKind.Utc),
                    Capaciteit = 14,
                    Status = Trainingsstatus.Geannuleerd
                });
        });

        modelBuilder.Entity<Trainingsdeelname>(entity =>
        {
            entity.HasKey(deelname => new { deelname.TrainingId, deelname.LidId });

            entity.HasOne(deelname => deelname.Training)
                .WithMany(training => training.Trainingsdeelnames)
                .HasForeignKey(deelname => deelname.TrainingId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(deelname => deelname.Lid)
                .WithMany(lid => lid.Trainingsdeelnames)
                .HasForeignKey(deelname => deelname.LidId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasData(
                new Trainingsdeelname
                {
                    TrainingId = 1,
                    LidId = 4,
                    IngeschrevenOp = new DateTime(2026, 11, 26, 9, 2, 0, DateTimeKind.Utc),
                    Inschrijfstatus = Inschrijfstatus.Bevestigd,
                    Aanwezigheidsstatus = Aanwezigheidsstatus.Aanwezig
                },
                new Trainingsdeelname
                {
                    TrainingId = 1,
                    LidId = 5,
                    IngeschrevenOp = new DateTime(2026, 11, 26, 9, 14, 0, DateTimeKind.Utc),
                    Inschrijfstatus = Inschrijfstatus.Bevestigd,
                    Aanwezigheidsstatus = Aanwezigheidsstatus.Afwezig
                },
                new Trainingsdeelname
                {
                    TrainingId = 2,
                    LidId = 1,
                    IngeschrevenOp = new DateTime(2026, 12, 2, 14, 12, 0, DateTimeKind.Utc),
                    Inschrijfstatus = Inschrijfstatus.Bevestigd,
                    Aanwezigheidsstatus = Aanwezigheidsstatus.Onbekend
                },
                new Trainingsdeelname
                {
                    TrainingId = 2,
                    LidId = 2,
                    IngeschrevenOp = new DateTime(2026, 12, 2, 14, 28, 0, DateTimeKind.Utc),
                    Inschrijfstatus = Inschrijfstatus.Bevestigd,
                    Aanwezigheidsstatus = Aanwezigheidsstatus.Onbekend
                },
                new Trainingsdeelname
                {
                    TrainingId = 2,
                    LidId = 3,
                    IngeschrevenOp = new DateTime(2026, 12, 3, 17, 3, 0, DateTimeKind.Utc),
                    Inschrijfstatus = Inschrijfstatus.Wachtlijst,
                    Aanwezigheidsstatus = Aanwezigheidsstatus.Onbekend
                },
                new Trainingsdeelname
                {
                    TrainingId = 3,
                    LidId = 4,
                    IngeschrevenOp = new DateTime(2026, 12, 4, 10, 6, 0, DateTimeKind.Utc),
                    Inschrijfstatus = Inschrijfstatus.Bevestigd,
                    Aanwezigheidsstatus = Aanwezigheidsstatus.Onbekend
                },
                new Trainingsdeelname
                {
                    TrainingId = 3,
                    LidId = 6,
                    IngeschrevenOp = new DateTime(2026, 12, 4, 10, 18, 0, DateTimeKind.Utc),
                    Inschrijfstatus = Inschrijfstatus.Bevestigd,
                    Aanwezigheidsstatus = Aanwezigheidsstatus.Onbekend
                },
                new Trainingsdeelname
                {
                    TrainingId = 3,
                    LidId = 7,
                    IngeschrevenOp = new DateTime(2026, 12, 4, 10, 31, 0, DateTimeKind.Utc),
                    Inschrijfstatus = Inschrijfstatus.Bevestigd,
                    Aanwezigheidsstatus = Aanwezigheidsstatus.Onbekend
                });
        });

        modelBuilder.Entity<Lidmaatschapsformule>(entity =>
        {
            entity.HasKey(formule => formule.Id);
            entity.Property(formule => formule.Naam).IsRequired();

            entity.HasData(
                new Lidmaatschapsformule
                {
                    Id = 1,
                    Naam = "Jeugd jaarlidmaatschap",
                    Prijs = 240.00m,
                    DuurInMaanden = 12
                },
                new Lidmaatschapsformule
                {
                    Id = 2,
                    Naam = "Senior jaarlidmaatschap",
                    Prijs = 360.00m,
                    DuurInMaanden = 12
                });
        });

        modelBuilder.Entity<Betaling>(entity =>
        {
            entity.HasKey(betaling => betaling.Id);
            entity.Property(betaling => betaling.Referentie).IsRequired();
            entity.HasIndex(betaling => betaling.Referentie).IsUnique();

            entity.HasOne(betaling => betaling.Lid)
                .WithMany(lid => lid.Betalingen)
                .HasForeignKey(betaling => betaling.LidId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(betaling => betaling.Formule)
                .WithMany(formule => formule.Betalingen)
                .HasForeignKey(betaling => betaling.FormuleId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasData(
                new Betaling
                {
                    Id = 1,
                    LidId = 1,
                    FormuleId = 1,
                    Bedrag = 240.00m,
                    BetaaldOp = new DateTime(2026, 8, 14, 8, 42, 0, DateTimeKind.Utc),
                    Referentie = "SC-2026-0001"
                },
                new Betaling
                {
                    Id = 2,
                    LidId = 2,
                    FormuleId = 1,
                    Bedrag = 240.00m,
                    BetaaldOp = new DateTime(2026, 8, 14, 9, 5, 0, DateTimeKind.Utc),
                    Referentie = "SC-2026-0002"
                },
                new Betaling
                {
                    Id = 3,
                    LidId = 3,
                    FormuleId = 1,
                    Bedrag = 240.00m,
                    BetaaldOp = new DateTime(2026, 8, 18, 17, 50, 0, DateTimeKind.Utc),
                    Referentie = "SC-2026-0003"
                },
                new Betaling
                {
                    Id = 4,
                    LidId = 4,
                    FormuleId = 2,
                    Bedrag = 360.00m,
                    BetaaldOp = new DateTime(2026, 7, 20, 13, 15, 0, DateTimeKind.Utc),
                    Referentie = "SC-2026-0004"
                },
                new Betaling
                {
                    Id = 5,
                    LidId = 5,
                    FormuleId = 2,
                    Bedrag = 360.00m,
                    BetaaldOp = new DateTime(2026, 7, 22, 18, 12, 0, DateTimeKind.Utc),
                    Referentie = "SC-2026-0005"
                },
                new Betaling
                {
                    Id = 6,
                    LidId = 6,
                    FormuleId = 2,
                    Bedrag = 360.00m,
                    BetaaldOp = new DateTime(2026, 8, 19, 20, 24, 0, DateTimeKind.Utc),
                    Referentie = "SC-2026-0006"
                },
                new Betaling
                {
                    Id = 7,
                    LidId = 7,
                    FormuleId = 2,
                    Bedrag = 360.00m,
                    BetaaldOp = new DateTime(2026, 8, 21, 10, 10, 0, DateTimeKind.Utc),
                    Referentie = "SC-2026-0007"
                });
        });
    }
}
