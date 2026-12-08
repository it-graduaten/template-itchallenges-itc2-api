using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportclubAPI.Models;

namespace SportclubAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamsController : ControllerBase
{
    private readonly SportclubAPIContext _context;

    public TeamsController(SportclubAPIContext context)
    {
        _context = context;
    }

    [HttpGet("{teamId}/coach")]
    public async Task<IActionResult> HaalVasteCoachOp(int teamId)
    {
        var team = await _context.Teams
            .AsNoTracking()
            .Include(team => team.Coach)
            .FirstOrDefaultAsync(team => team.Id == teamId);

        if (team is null)
        {
            return NotFound("Er kon geen team met dit ID gevonden worden.");
        }

        if (team.Coach is null)
        {
            return NotFound("Er kon geen vaste coach voor dit team gevonden worden.");
        }

        return Ok(new { team.Coach.Id, team.Coach.Naam, team.Coach.Email });
    }

    [HttpPut("{teamId}/coach")]
    public async Task<IActionResult> WijzigVasteCoach(int teamId, Team teamgegevens)
    {
        var team = await _context.Teams.FindAsync(teamId);

        if (team is null)
        {
            return NotFound("Er kon geen team met dit ID gevonden worden.");
        }

        var coach = await _context.Coaches
            .FirstOrDefaultAsync(coach => coach.Id == teamgegevens.CoachId);

        if (coach is null)
        {
            return NotFound("Er kon geen coach met dit ID gevonden worden.");
        }

        team.CoachId = coach.Id;
        await _context.SaveChangesAsync();

        return Ok(new { coach.Id, coach.Naam, coach.Email });
    }

    [HttpGet("{teamId}/leden")]
    public async Task<IActionResult> HaalTeamledenOp(int teamId)
    {
        var team = await _context.Teams
            .Include(team => team.Teamlidmaatschappen)
                .ThenInclude(lidmaatschap => lidmaatschap.Lid)
            .FirstOrDefaultAsync(team => team.Id == teamId);
        if (team is null)
        {
            return NotFound("Er kon geen team met dit ID gevonden worden.");
        }

        var leden = team.Teamlidmaatschappen
            .OrderBy(lidmaatschap => lidmaatschap.LidId)
            .Select(lidmaatschap => new
            {
                lidmaatschap.LidId,
                lidmaatschap.Lid.Naam,
                lidmaatschap.LidSinds
            })
            .ToList();

        return Ok(leden);
    }

    [HttpPost("{teamId}/leden")]
    public async Task<IActionResult> VoegLidToeAanTeam(int teamId, Teamlidmaatschap lidmaatschap)
    {
        var teamBestaat = await _context.Teams.AnyAsync(team => team.Id == teamId);
        if (!teamBestaat)
        {
            return NotFound("Er kon geen team met dit ID gevonden worden.");
        }

        var lidBestaat = await _context.Leden.AnyAsync(lid => lid.Id == lidmaatschap.LidId);
        if (!lidBestaat)
        {
            return NotFound("Er kon geen lid met dit ID gevonden worden.");
        }

        var lidIsAlTeamlid = await _context.Teamlidmaatschappen.AnyAsync(bestaandLidmaatschap =>
            bestaandLidmaatschap.TeamId == teamId && bestaandLidmaatschap.LidId == lidmaatschap.LidId);
        
        if (lidIsAlTeamlid)
        {
            return Conflict("Dit lid is al gekoppeld aan dit team.");
        }

        lidmaatschap.TeamId = teamId;
        _context.Teamlidmaatschappen.Add(lidmaatschap);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(HaalTeamledenOp),
            new { teamId },
            new
            {
                lidmaatschap.TeamId,
                lidmaatschap.LidId,
                lidmaatschap.LidSinds
            });
    }

    [HttpDelete("{teamId}/leden/{lidId}")]
    public async Task<IActionResult> VerwijderLidUitTeam(int teamId, int lidId)
    {
        var lidmaatschap = await _context.Teamlidmaatschappen.FindAsync(lidId, teamId);

        if (lidmaatschap is null)
        {
            return NotFound("Het teamlidmaatschap voor dit team en lid kon niet gevonden worden.");
        }

        _context.Teamlidmaatschappen.Remove(lidmaatschap);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
