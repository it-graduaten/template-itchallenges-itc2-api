using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportclubAPI.Models;

namespace SportclubAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoachesController : ControllerBase
{
    private readonly SportclubAPIContext _context;

    public CoachesController(SportclubAPIContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> HaalCoachesOp()
    {
        var coaches = await _context.Coaches
            .OrderBy(coach => coach.Id)
            .Select(coach => new { coach.Id, coach.Naam, coach.Email })
            .ToListAsync();

        return Ok(coaches);
    }

    [HttpPost]
    public async Task<IActionResult> RegistreerCoach(Coach coach)
    {
        if (string.IsNullOrWhiteSpace(coach.Naam))
        {
            return BadRequest("De naam van de coach is verplicht.");
        }

        if (string.IsNullOrWhiteSpace(coach.Email) || !new EmailAddressAttribute().IsValid(coach.Email))
        {
            return BadRequest("Geef een geldig e-mailadres voor de coach op.");
        }

        _context.Coaches.Add(coach);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(HaalCoachesOp),
            routeValues: null,
            value: new { coach.Id, coach.Naam, coach.Email });
    }
}
