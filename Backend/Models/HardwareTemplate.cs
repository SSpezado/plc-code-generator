namespace PlcGenerator.Api.Models;

public class HardwareTemplate
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Manufacturer { get; set; } = string.Empty;
    public string CpuModel { get; set; } = string.Empty;
    public PlcVendor Vendor { get; set; } = PlcVendor.Siemens;
    public string FirmwareVersion { get; set; } = string.Empty;
    public string IoConfiguration { get; set; } = "{}"; // JSON
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
