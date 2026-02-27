using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlcGenerator.Api.Data;
using PlcGenerator.Api.Models;
using PlcGenerator.Api.Services;

namespace PlcGenerator.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CodeBlocksController : ControllerBase
{
    private readonly PlcGeneratorDbContext _db;
    private readonly ILinterService _linter;
    private readonly IGeneratorService _generator;
    private readonly IExportService _export;

    public CodeBlocksController(PlcGeneratorDbContext db, ILinterService linter, IGeneratorService generator, IExportService export)
    {
        _db = db; _linter = linter; _generator = generator; _export = export;
    }

    [HttpGet("project/{projectId:guid}")]
    public async Task<IActionResult> GetByProject(Guid projectId) =>
        Ok(await _db.CodeBlocks.Where(cb => cb.ProjectId == projectId).ToListAsync());

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var block = await _db.CodeBlocks.Include(cb => cb.History).FirstOrDefaultAsync(cb => cb.Id == id);
        return block is null ? NotFound() : Ok(block);
    }

    /// <summary>Generate ST code from a natural language prompt.</summary>
    [HttpPost("generate")]
    public async Task<IActionResult> Generate([FromBody] GenerateBlockRequest req)
    {
        var generationReq = new GenerationRequest
        {
            NaturalLanguagePrompt = req.NaturalLanguagePrompt,
            BlockName = req.BlockName,
            Variables = req.Variables.Select(v => new VariableHint
            {
                Name = v.Name,
                DataType = v.DataType,
                Direction = v.Direction
            }).ToList()
        };

        string stCode = _generator.GenerateStructuredText(generationReq);

        var block = new CodeBlock
        {
            ProjectId = req.ProjectId,
            Name = req.BlockName,
            NaturalLanguagePrompt = req.NaturalLanguagePrompt,
            StructuredTextCode = stCode,
            TargetVendor = Enum.Parse<PlcVendor>(req.TargetVendor, true),
            Status = BlockStatus.Draft
        };
        _db.CodeBlocks.Add(block);
        await _db.SaveChangesAsync();
        return Ok(block);
    }

    /// <summary>Validate a code block using the static linter.</summary>
    [HttpPost("{id:guid}/lint")]
    public async Task<IActionResult> Lint(Guid id)
    {
        var block = await _db.CodeBlocks.FindAsync(id);
        if (block is null) return NotFound();
        var result = _linter.Analyze(block.StructuredTextCode);
        if (result.IsValid)
        {
            block.Status = BlockStatus.Validated;
            await _db.SaveChangesAsync();
        }
        return Ok(result);
    }

    /// <summary>Update a code block's ST code (saves a version snapshot).</summary>
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateBlockRequest req)
    {
        var block = await _db.CodeBlocks.Include(cb => cb.History).FirstOrDefaultAsync(cb => cb.Id == id);
        if (block is null) return NotFound();

        // Archive current version
        block.History.Add(new CodeBlockVersion
        {
            CodeBlockId = id,
            StructuredTextCode = block.StructuredTextCode,
            Version = block.Version,
            ChangeNote = req.ChangeNote ?? "Manual edit"
        });

        block.StructuredTextCode = req.StructuredTextCode;
        block.Version++;
        block.Status = BlockStatus.Draft; // Must re-lint after edit
        await _db.SaveChangesAsync();

        return Ok(block);
    }

    /// <summary>Export a validated block to the target format.</summary>
    [HttpGet("{id:guid}/export")]
    public async Task<IActionResult> Export(Guid id)
    {
        var block = await _db.CodeBlocks.FindAsync(id);
        if (block is null) return NotFound();
        if (block.Status != BlockStatus.Validated)
            return BadRequest(new { error = "Block must be validated before export. Run /lint first." });

        var (content, fileName, mediaType) = _export.ExportBlock(block);
        block.Status = BlockStatus.Exported;
        await _db.SaveChangesAsync();

        return File(content, mediaType, fileName);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var block = await _db.CodeBlocks.FindAsync(id);
        if (block is null) return NotFound();
        _db.CodeBlocks.Remove(block);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}

public record VariableHintDto(string Name, string DataType, string Direction);
public record GenerateBlockRequest(Guid ProjectId, string BlockName, string NaturalLanguagePrompt, string TargetVendor, List<VariableHintDto> Variables);
public record UpdateBlockRequest(string StructuredTextCode, string? ChangeNote);
