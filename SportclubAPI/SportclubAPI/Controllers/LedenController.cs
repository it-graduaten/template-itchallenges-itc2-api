using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportclubAPI.Models;

namespace SportclubAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LedenController : ControllerBase
{
    private readonly SportclubAPIContext _context;

    public LedenController(SportclubAPIContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> HaalAlleLedenOp()
    {
        var leden = await _context.Leden
            .OrderBy(lid => lid.Id)
            .Select(lid => new { lid.Id, lid.Naam })
            .ToListAsync();

        return Ok(leden);
    }

    [HttpGet("{lidId:int}")]
    public async Task<IActionResult> HaalLidOp(int lidId)
    {
        var lid = await _context.Leden
            .Where(lid => lid.Id == lidId)
            .Select(lid => new
            {
                lid.Id,
                lid.Naam,
                lid.Email,
                lid.FormuleId,
                lid.GeldigVanaf,
                lid.GeldigTot
            })
            .FirstOrDefaultAsync();

        if (lid is null)
        {
            return NotFound("Er kon geen lid met dit ID gevonden worden.");
        }

        return Ok(lid);
    }

    [HttpPost]
    public async Task<IActionResult> RegistreerLid(Lid lid)
    {
        if (string.IsNullOrWhiteSpace(lid.Naam))
        {
            return BadRequest("De naam van het lid is verplicht.");
        }

        if (string.IsNullOrWhiteSpace(lid.Email) || !new EmailAddressAttribute().IsValid(lid.Email))
        {
            return BadRequest("Geef een geldig e-mailadres op.");
        }

        if (lid.GeldigVanaf == default || lid.GeldigTot == default || lid.GeldigTot < lid.GeldigVanaf)
        {
            return BadRequest("De einddatum moet op of na de begindatum liggen.");
        }

        var formuleBestaat = await _context.Lidmaatschapsformules
            .AnyAsync(formule => formule.Id == lid.FormuleId);
            
        if (!formuleBestaat)
        {
            return NotFound("Er kon geen lidmaatschapsformule met dit ID gevonden worden.");
        }

        _context.Leden.Add(lid);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(HaalLidOp),
            new { lidId = lid.Id },
            new
            {
                lid.Id,
                lid.Naam,
                lid.Email,
                lid.FormuleId,
                lid.GeldigVanaf,
                lid.GeldigTot
            });
    }
}
