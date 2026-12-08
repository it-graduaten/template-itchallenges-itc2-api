using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportclubAPI.Models;

namespace SportclubAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TrainingenController : ControllerBase
{
    private readonly SportclubAPIContext _context;

    public TrainingenController(SportclubAPIContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> PlanTraining(Training training)
    {
        var team = await _context.Teams.FindAsync(training.TeamId);
        if (team is null)
        {
            return NotFound("Er kon geen team met dit ID gevonden worden.");
        }

        var coach = await _context.Coaches.FindAsync(training.CoachId);
        if (coach is null)
        {
            return NotFound("Er kon geen coach met dit ID gevonden worden.");
        }

        var faciliteit = await _context.Faciliteiten.FindAsync(training.FaciliteitId);
        if (faciliteit is null)
        {
            return NotFound("Er kon geen faciliteit met dit ID gevonden worden.");
        }

        if (!TijdsintervalIsGeldig(training.Start, training.Einde))
        {
            return BadRequest("De eindtijd moet na de starttijd liggen en beide tijdstippen moeten in UTC zijn opgegeven.");
        }

        if (training.Capaciteit < 1 || training.Capaciteit > faciliteit.Capaciteit)
        {
            return BadRequest("De capaciteit moet minstens één plaats bevatten en mag niet groter zijn dan de capaciteit van de faciliteit.");
        }

        var heeftOverlapping = await _context.Trainingen.AnyAsync(bestaandeTraining =>
            bestaandeTraining.Status == Trainingsstatus.Gepland &&
            bestaandeTraining.Start < training.Einde &&
            bestaandeTraining.Einde > training.Start &&
            (bestaandeTraining.TeamId == training.TeamId ||
             bestaandeTraining.CoachId == training.CoachId ||
             bestaandeTraining.FaciliteitId == training.FaciliteitId));

        if (heeftOverlapping)
        {
            return Conflict("Het team, de coach of de faciliteit is al ingepland tijdens dit tijdslot.");
        }

        training.Status = Trainingsstatus.Gepland;
        _context.Trainingen.Add(training);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(WijzigGeplandeTraining),
            new { trainingId = training.Id },
            new
            {
                training.Id,
                training.TeamId,
                training.CoachId,
                training.FaciliteitId,
                training.Start,
                training.Einde,
                training.Capaciteit,
                Status = training.Status.ToString()
            });
    }

    [HttpPut("{trainingId}")]
    public async Task<IActionResult> WijzigGeplandeTraining(int trainingId, Training gewijzigdeTraining)
    {
        var training = await _context.Trainingen.FindAsync(trainingId);
        if (training is null)
        {
            return NotFound("Er kon geen training met dit ID gevonden worden.");
        }

        var team = await _context.Teams.FindAsync(gewijzigdeTraining.TeamId);
        if (team is null)
        {
            return NotFound("Er kon geen team met dit ID gevonden worden.");
        }

        var coach = await _context.Coaches.FindAsync(gewijzigdeTraining.CoachId);
        if (coach is null)
        {
            return NotFound("Er kon geen coach met dit ID gevonden worden.");
        }

        var faciliteit = await _context.Faciliteiten.FindAsync(gewijzigdeTraining.FaciliteitId);
        if (faciliteit is null)
        {
            return NotFound("Er kon geen faciliteit met dit ID gevonden worden.");
        }

        if (!TijdsintervalIsGeldig(gewijzigdeTraining.Start, gewijzigdeTraining.Einde))
        {
            return BadRequest("De eindtijd moet na de starttijd liggen en beide tijdstippen moeten in UTC zijn opgegeven.");
        }

        if (gewijzigdeTraining.Capaciteit < 1 || gewijzigdeTraining.Capaciteit > faciliteit.Capaciteit)
        {
            return BadRequest("De capaciteit moet minstens één plaats bevatten en mag niet groter zijn dan de capaciteit van de faciliteit.");
        }

        if (training.Status == Trainingsstatus.Geannuleerd || training.Start <= DateTime.UtcNow)
        {
            return Conflict("Een begonnen of geannuleerde training kan niet gewijzigd worden.");
        }

        var deelnames = await _context.Trainingsdeelnames
            .Where(deelname => deelname.TrainingId == trainingId)
            .ToListAsync();

        if (training.TeamId != gewijzigdeTraining.TeamId && deelnames.Count > 0)
        {
            return Conflict("Het team kan niet gewijzigd worden zolang er inschrijvingen voor de training bestaan.");
        }

        var aantalBevestigdeDeelnames = deelnames.Count(deelname =>
            deelname.Inschrijfstatus == Inschrijfstatus.Bevestigd);
        if (gewijzigdeTraining.Capaciteit < aantalBevestigdeDeelnames)
        {
            return Conflict("De capaciteit mag niet lager zijn dan het aantal bevestigde deelnemers.");
        }

        var heeftOverlapping = await _context.Trainingen.AnyAsync(bestaandeTraining =>
            bestaandeTraining.Id != trainingId &&
            bestaandeTraining.Status == Trainingsstatus.Gepland &&
            bestaandeTraining.Start < gewijzigdeTraining.Einde &&
            bestaandeTraining.Einde > gewijzigdeTraining.Start &&
            (bestaandeTraining.TeamId == gewijzigdeTraining.TeamId ||
             bestaandeTraining.CoachId == gewijzigdeTraining.CoachId ||
             bestaandeTraining.FaciliteitId == gewijzigdeTraining.FaciliteitId));

        if (heeftOverlapping)
        {
            return Conflict("Het team, de coach of de faciliteit is al ingepland tijdens dit tijdslot.");
        }

        var oudeCapaciteit = training.Capaciteit;
        training.TeamId = gewijzigdeTraining.TeamId;
        training.CoachId = gewijzigdeTraining.CoachId;
        training.FaciliteitId = gewijzigdeTraining.FaciliteitId;
        training.Start = gewijzigdeTraining.Start;
        training.Einde = gewijzigdeTraining.Einde;
        training.Capaciteit = gewijzigdeTraining.Capaciteit;

        if (training.Capaciteit > oudeCapaciteit)
        {
            var aantalBeschikbarePlaatsen = training.Capaciteit - aantalBevestigdeDeelnames;
            var wachtenden = deelnames
                .Where(deelname => deelname.Inschrijfstatus == Inschrijfstatus.Wachtlijst)
                .OrderBy(deelname => deelname.IngeschrevenOp)
                .ThenBy(deelname => deelname.LidId)
                .Take(aantalBeschikbarePlaatsen);

            foreach (var deelname in wachtenden)
            {
                deelname.Inschrijfstatus = Inschrijfstatus.Bevestigd;
            }
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            training.Id,
            training.TeamId,
            training.CoachId,
            training.FaciliteitId,
            training.Start,
            training.Einde,
            training.Capaciteit,
            Status = training.Status.ToString()
        });
    }

    [HttpPost("{trainingId}/annuleren")]
    public async Task<IActionResult> AnnuleerTraining(int trainingId)
    {
        var training = await _context.Trainingen.FindAsync(trainingId);
        if (training is null)
        {
            return NotFound("Er kon geen training met dit ID gevonden worden.");
        }

        if (training.Status == Trainingsstatus.Geannuleerd)
        {
            return Ok(new { training.Id, Status = training.Status.ToString() });
        }

        if (training.Start <= DateTime.UtcNow)
        {
            return Conflict("Een training die al begonnen is, kan niet meer geannuleerd worden.");
        }

        training.Status = Trainingsstatus.Geannuleerd;
        await _context.SaveChangesAsync();

        return Ok(new { training.Id, Status = training.Status.ToString() });
    }

    private static bool TijdsintervalIsGeldig(DateTime start, DateTime einde)
    {
        return einde > start &&
               start.Kind == DateTimeKind.Utc &&
               einde.Kind == DateTimeKind.Utc;
    }
}
