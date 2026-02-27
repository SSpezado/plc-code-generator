using Microsoft.EntityFrameworkCore;
using PlcGenerator.Api.Models;

namespace PlcGenerator.Api.Data;

public class PlcGeneratorDbContext : DbContext
{
    public PlcGeneratorDbContext(DbContextOptions<PlcGeneratorDbContext> options) : base(options) { }

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<CodeBlock> CodeBlocks => Set<CodeBlock>();
    public DbSet<CodeBlockVersion> CodeBlockVersions => Set<CodeBlockVersion>();
    public DbSet<HardwareTemplate> HardwareTemplates => Set<HardwareTemplate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Project>(e =>
        {
            e.HasKey(p => p.Id);
            e.Property(p => p.Name).IsRequired().HasMaxLength(200);
            e.HasMany(p => p.CodeBlocks).WithOne(cb => cb.Project).HasForeignKey(cb => cb.ProjectId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CodeBlock>(e =>
        {
            e.HasKey(cb => cb.Id);
            e.Property(cb => cb.Name).IsRequired().HasMaxLength(200);
            e.HasMany(cb => cb.History).WithOne(v => v.CodeBlock).HasForeignKey(v => v.CodeBlockId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CodeBlockVersion>(e =>
        {
            e.HasKey(v => v.Id);
        });

        modelBuilder.Entity<HardwareTemplate>(e =>
        {
            e.HasKey(h => h.Id);
            e.Property(h => h.Name).IsRequired().HasMaxLength(200);
        });
    }
}
