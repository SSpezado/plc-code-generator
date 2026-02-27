namespace PlcGenerator.Api.Models;

public enum PlcVendor { Siemens, ABB }
public enum BlockStatus { Draft, Validated, Exported }

public class CodeBlock
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ProjectId { get; set; }
    public Project Project { get; set; } = null!;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string StructuredTextCode { get; set; } = string.Empty;
    public string NaturalLanguagePrompt { get; set; } = string.Empty;
    public int Version { get; set; } = 1;
    public PlcVendor TargetVendor { get; set; } = PlcVendor.Siemens;
    public BlockStatus Status { get; set; } = BlockStatus.Draft;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<CodeBlockVersion> History { get; set; } = new List<CodeBlockVersion>();
}

public class CodeBlockVersion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CodeBlockId { get; set; }
    public CodeBlock CodeBlock { get; set; } = null!;
    public string StructuredTextCode { get; set; } = string.Empty;
    public int Version { get; set; }
    public DateTime SavedAt { get; set; } = DateTime.UtcNow;
    public string ChangeNote { get; set; } = string.Empty;
}
