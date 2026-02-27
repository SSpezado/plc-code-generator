using Microsoft.EntityFrameworkCore;
using PlcGenerator.Api.Data;
using PlcGenerator.Api.Services;
using System.Net.Sockets;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "PLC Code Generator API", Version = "v1", Description = "REST API for IEC 61131-3 Structured Text generation, linting and export." });
});

// --- Auto-detect PostgreSQL; fall back to InMemory if not available ---
static bool IsPostgresAvailable(string? connectionString)
{
    if (string.IsNullOrWhiteSpace(connectionString)) return false;
    try
    {
        // Parse host/port from connection string
        var host = "localhost"; var port = 5432;
        foreach (var part in connectionString.Split(';'))
        {
            var kv = part.Trim().Split('=');
            if (kv.Length != 2) continue;
            if (kv[0].Trim().Equals("Host", StringComparison.OrdinalIgnoreCase)) host = kv[1].Trim();
            if (kv[0].Trim().Equals("Port", StringComparison.OrdinalIgnoreCase)) int.TryParse(kv[1].Trim(), out port);
        }
        using var tcp = new TcpClient();
        var result = tcp.BeginConnect(host, port, null, null);
        bool connected = result.AsyncWaitHandle.WaitOne(TimeSpan.FromSeconds(1));
        return connected && tcp.Connected;
    }
    catch { return false; }
}

var connStr = builder.Configuration.GetConnectionString("DefaultConnection");
bool usePostgres = IsPostgresAvailable(connStr);

if (usePostgres)
{
    Console.WriteLine("✅ PostgreSQL detected — using persistent database.");
    builder.Services.AddDbContext<PlcGeneratorDbContext>(options =>
        options.UseNpgsql(connStr));
}
else
{
    Console.WriteLine("⚠️  PostgreSQL not available — using InMemory database (data will not persist after restart).");
    builder.Services.AddDbContext<PlcGeneratorDbContext>(options =>
        options.UseInMemoryDatabase("PlcGeneratorDev"));
}

// Application Services
builder.Services.AddScoped<ILinterService, LinterService>();
builder.Services.AddScoped<IGeneratorService, GeneratorService>();
builder.Services.AddScoped<IExportService, ExportService>();

// CORS for React frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
        policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "PLC Generator v1"));
}

// Only run migrations when PostgreSQL is being used
if (usePostgres)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PlcGeneratorDbContext>();
    try { db.Database.Migrate(); }
    catch (Exception ex) { Console.WriteLine($"[WARN] Migration failed: {ex.Message}"); }
}

// Seed InMemory database with hardware templates
if (!usePostgres)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PlcGeneratorDbContext>();
    db.Database.EnsureCreated();
    if (!db.HardwareTemplates.Any())
    {
        db.HardwareTemplates.AddRange(
            new PlcGenerator.Api.Models.HardwareTemplate { Id = Guid.NewGuid(), Name = "Siemens S7-1500", Manufacturer = "Siemens", CpuModel = "CPU 1515-2 PN", Vendor = PlcGenerator.Api.Models.PlcVendor.Siemens, FirmwareVersion = "V3.1", IoConfiguration = "{\"digitalInputs\": 32, \"digitalOutputs\": 32}", CreatedAt = DateTime.UtcNow },
            new PlcGenerator.Api.Models.HardwareTemplate { Id = Guid.NewGuid(), Name = "ABB AC500", Manufacturer = "ABB", CpuModel = "PM573-ETH", Vendor = PlcGenerator.Api.Models.PlcVendor.ABB, FirmwareVersion = "V3.8", IoConfiguration = "{\"digitalInputs\": 24, \"digitalOutputs\": 24}", CreatedAt = DateTime.UtcNow }
        );
        db.SaveChanges();
    }
}

app.UseCors("AllowFrontend");
app.UseAuthorization();
app.MapControllers();

app.Run();
