using System.Text;
using System.Xml.Linq;
using PlcGenerator.Api.Models;

namespace PlcGenerator.Api.Services;

public interface IExportService
{
    (byte[] content, string fileName, string mediaType) ExportBlock(CodeBlock block);
}

public class ExportService : IExportService
{
    public (byte[] content, string fileName, string mediaType) ExportBlock(CodeBlock block)
    {
        return block.TargetVendor switch
        {
            PlcVendor.Siemens => ExportSiemens(block),
            PlcVendor.ABB => ExportPLCopen(block),
            _ => throw new ArgumentException($"Unsupported vendor: {block.TargetVendor}")
        };
    }

    /// <summary>
    /// Generates a TIA Portal Openness-compatible XML file embedding the SCL code.
    /// </summary>
    private (byte[] content, string fileName, string mediaType) ExportSiemens(CodeBlock block)
    {
        // TIA Portal Openness XML schema (simplified export format)
        var doc = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement("Document",
                new XElement("Engineering",
                    new XAttribute("version", "V19")),
                new XElement("SW.Blocks.FB",
                    new XAttribute("ID", "0"),
                    new XElement("AttributeList",
                        new XElement("AutoNumber", "true"),
                        new XElement("HeaderAuthor", "PlcGenerator"),
                        new XElement("HeaderFamily", "Generated"),
                        new XElement("HeaderName", block.Name),
                        new XElement("HeaderVersion", $"0.{block.Version}"),
                        new XElement("Interface",
                            new XElement("Sections",
                                new XElement("Section",
                                    new XAttribute("Name", "Input")),
                                new XElement("Section",
                                    new XAttribute("Name", "Output")),
                                new XElement("Section",
                                    new XAttribute("Name", "InOut")),
                                new XElement("Section",
                                    new XAttribute("Name", "Static")),
                                new XElement("Section",
                                    new XAttribute("Name", "Temp")),
                                new XElement("Section",
                                    new XAttribute("Name", "Constant")))),
                        new XElement("MemoryLayout", "Optimized"),
                        new XElement("Name", block.Name),
                        new XElement("Number", "1"),
                        new XElement("ProgrammingLanguage", "SCL")),
                    new XElement("ObjectList",
                        new XElement("SW.Blocks.CompileUnit",
                            new XAttribute("ID", "1"),
                            new XAttribute("CompositionName", "CompileUnits"),
                            new XElement("AttributeList",
                                new XElement("NetworkSource",
                                    new XElement("StructuredText",
                                        new XCData(block.StructuredTextCode))),
                                new XElement("ProgrammingLanguage", "SCL")))))));

        string xml = doc.ToString();
        return (Encoding.UTF8.GetBytes(xml), $"{block.Name}_TIA.xml", "application/xml");
    }

    /// <summary>
    /// Generates a PLCopen XML file compatible with ABB Automation Builder and Codesys.
    /// </summary>
    private (byte[] content, string fileName, string mediaType) ExportPLCopen(CodeBlock block)
    {
        var ns = XNamespace.Get("http://www.plcopen.org/xml/tc6_0201");
        var doc = new XDocument(
            new XDeclaration("1.0", "utf-8", null),
            new XElement(ns + "project",
                new XAttribute("xmlns", "http://www.plcopen.org/xml/tc6_0201"),
                new XElement(ns + "fileHeader",
                    new XAttribute("companyName", "PlcGenerator"),
                    new XAttribute("productName", "PLC Code Generator"),
                    new XAttribute("productVersion", "1.0"),
                    new XAttribute("creationDateTime", DateTime.UtcNow.ToString("s"))),
                new XElement(ns + "contentHeader",
                    new XAttribute("name", block.Name),
                    new XAttribute("version", $"0.{block.Version}"),
                    new XElement(ns + "coordinateInfo",
                        new XElement(ns + "fbd",
                            new XElement(ns + "scaling",
                                new XAttribute("x", "1"),
                                new XAttribute("y", "1"))),
                        new XElement(ns + "ld",
                            new XElement(ns + "scaling",
                                new XAttribute("x", "1"),
                                new XAttribute("y", "1"))),
                        new XElement(ns + "sfc",
                            new XElement(ns + "scaling",
                                new XAttribute("x", "1"),
                                new XAttribute("y", "1"))))),
                new XElement(ns + "types",
                    new XElement(ns + "pous",
                        new XElement(ns + "pou",
                            new XAttribute("name", block.Name),
                            new XAttribute("pouType", "functionBlock"),
                            new XElement(ns + "interface"),
                            new XElement(ns + "body",
                                new XElement(ns + "ST",
                                    new XElement(ns + "xhtml",
                                        new XCData(block.StructuredTextCode))))))),
                new XElement(ns + "instances",
                    new XElement(ns + "configurations"))));

        string xml = doc.ToString();
        return (Encoding.UTF8.GetBytes(xml), $"{block.Name}_PLCopen.xml", "application/xml");
    }
}
