using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportclubAPI.Models;

namespace SportclubAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SportenController : ControllerBase
{
    private readonly SportclubAPIContext _context;

    public SportenController(SportclubAPIContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> HaalAlleSportenOp()
    {
        var sporten = await _context.Sporten
            .OrderBy(sport => sport.Id)
            .Select(sport => new
            {
                sport.Id,
                sport.Naam,
                sport.Beschrijving
            })
            .ToListAsync();

        return Ok(sporten);
    }

    [HttpGet("{sportId}")]
    public async Task<IActionResult> HaalSportOp(int sportId)
    {
        var sport = await _context.Sporten
            .Where(sport => sport.Id == sportId)
            .Select(sport => new
            {
                sport.Id,
                sport.Naam,
                sport.Beschrijving
            })
            .FirstOrDefaultAsync();

        if (sport is null)
        {
            return NotFound("Er kon geen sport met dit ID gevonden worden.");
        }

        return Ok(sport);
    }

    [HttpPost]
    public async Task<IActionResult> MaakSportAan(Sport sport)
    {
        if (string.IsNullOrWhiteSpace(sport.Naam))
        {
            return BadRequest("De naam van de sport is verplicht.");
        }

        _context.Sporten.Add(sport);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(HaalSportOp),
            new { sportId = sport.Id },
            new { sport.Id, sport.Naam, sport.Beschrijving });
    }

    [HttpPut("{sportId}")]
    public async Task<IActionResult> WijzigSport(int sportId, Sport gewijzigdeSport)
    {
        if (string.IsNullOrWhiteSpace(gewijzigdeSport.Naam))
        {
            return BadRequest("De naam van de sport is verplicht.");
        }

        var sport = await _context.Sporten.FindAsync(sportId);
        if (sport is null)
        {
            return NotFound("Er kon geen sport met dit ID gevonden worden.");
        }

        sport.Naam = gewijzigdeSport.Naam;
        sport.Beschrijving = gewijzigdeSport.Beschrijving;

        await _context.SaveChangesAsync();

        return Ok(new { sport.Id, sport.Naam, sport.Beschrijving });
    }

    [HttpDelete("{sportId}")]
    public async Task<IActionResult> VerwijderSport(int sportId)
    {
        var sport = await _context.Sporten.FindAsync(sportId);
        if (sport is null)
        {
            return NotFound("Er kon geen sport met dit ID gevonden worden.");
        }

        var heeftTeams = await _context.Teams.AnyAsync(team => team.SportId == sportId);
        if (heeftTeams)
        {
            return Conflict("De sport kan niet verwijderd worden omdat er nog teams aan gekoppeld zijn.");
        }

        _context.Sporten.Remove(sport);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
