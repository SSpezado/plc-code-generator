using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlcGenerator.Api.Data;
using PlcGenerator.Api.Models;
using PlcGenerator.Api.Services;

namespace PlcGenerator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly PlcGeneratorDbContext _db;

    public ProjectsController(PlcGeneratorDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _db.Projects.Include(p => p.CodeBlocks).ToListAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var project = await _db.Projects.Include(p => p.CodeBlocks).FirstOrDefaultAsync(p => p.Id == id);
        return project is null ? NotFound() : Ok(project);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProjectRequest req)
    {
        var project = new Project { Name = req.Name, Description = req.Description };
        _db.Projects.Add(project);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = project.Id }, project);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var project = await _db.Projects.FindAsync(id);
        if (project is null) return NotFound();
        _db.Projects.Remove(project);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public record CreateProjectRequest(string Name, string Description);
