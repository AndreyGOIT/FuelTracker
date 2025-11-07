using FuelTracker.Api.Data;
using FuelTracker.Api.DTOs;
using FuelTracker.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace FuelTracker.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class FuelEntriesController : ControllerBase
{
    private readonly AppDbContext _db;
    public FuelEntriesController(AppDbContext db) => _db = db;

    // POST api/fuelentries
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] FuelEntryCreateModel model)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        if (model.OdometerKm < 0 || model.Liters <= 0 || model.AmountEur < 0)
            return BadRequest("Invalid input values.");

        var entity = new FuelEntry
        {
            OdometerKm = model.OdometerKm,
            Liters = model.Liters,
            AmountEur = model.AmountEur,
            DateUtc = model.DateUtc ?? DateTime.UtcNow
        };

        _db.FuelEntries.Add(entity);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
    }

    // GET api/fuelentries
    [HttpGet]
    public async Task<ActionResult<IEnumerable<FuelEntryDto>>> GetAll()
    {
        var entries = await _db.FuelEntries
    .AsNoTracking()
    .OrderBy(e => e.DateUtc)
    .ToListAsync();


        var dtos = new List<FuelEntryDto>();
        FuelEntry? prev = null;
        foreach (var e in entries)
        {
            decimal? consumption = null;

            if (prev != null)
            {
                var kmDiff = e.OdometerKm - prev.OdometerKm;

                if (kmDiff > 0)
                {
                    var raw = e.Liters / kmDiff;
                    consumption = Math.Round(raw, 4);
                }
            }


            dtos.Add(new FuelEntryDto
            {
                Id = e.Id,
                OdometerKm = e.OdometerKm,
                AmountEur = e.AmountEur,
                Liters = e.Liters,
                DateUtc = e.DateUtc,
                ConsumptionPerKm = consumption
            });

            prev = e;
        }

        // newest first
        return Ok(dtos.OrderByDescending(d => d.DateUtc));
    }

    // GET api/fuelentries/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<FuelEntry>> GetById(int id)
    {
        var e = await _db.FuelEntries.FindAsync(id);
        if (e == null) return NotFound();
        return Ok(e);
    }
}

public class FuelEntryCreateModel
{
    [Range(0, int.MaxValue)]
    public int OdometerKm { get; set; }

    [Range(0.01, double.MaxValue)]
    public decimal Liters { get; set; }

    [Range(0, double.MaxValue)]
    public decimal AmountEur { get; set; }

    public DateTime? DateUtc { get; set; }
}
