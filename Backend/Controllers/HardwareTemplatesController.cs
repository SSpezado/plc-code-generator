using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlcGenerator.Api.Data;
using PlcGenerator.Api.Models;

namespace PlcGenerator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HardwareTemplatesController : ControllerBase
{
    private readonly PlcGeneratorDbContext _db;

    public HardwareTemplatesController(PlcGeneratorDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _db.HardwareTemplates.ToListAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var template = await _db.HardwareTemplates.FindAsync(id);
        return template is null ? NotFound() : Ok(template);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] HardwareTemplate template)
    {
        template.Id = Guid.NewGuid();
        template.CreatedAt = DateTime.UtcNow;
        _db.HardwareTemplates.Add(template);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = template.Id }, template);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var template = await _db.HardwareTemplates.FindAsync(id);
        if (template is null) return NotFound();
        _db.HardwareTemplates.Remove(template);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
