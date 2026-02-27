using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PlcGenerator.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HardwareTemplates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Manufacturer = table.Column<string>(type: "text", nullable: false),
                    CpuModel = table.Column<string>(type: "text", nullable: false),
                    Vendor = table.Column<int>(type: "integer", nullable: false),
                    FirmwareVersion = table.Column<string>(type: "text", nullable: false),
                    IoConfiguration = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HardwareTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Projects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projects", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CodeBlocks",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    StructuredTextCode = table.Column<string>(type: "text", nullable: false),
                    NaturalLanguagePrompt = table.Column<string>(type: "text", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    TargetVendor = table.Column<int>(type: "integer", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CodeBlocks", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CodeBlocks_Projects_ProjectId",
                        column: x => x.ProjectId,
                        principalTable: "Projects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CodeBlockVersions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CodeBlockId = table.Column<Guid>(type: "uuid", nullable: false),
                    StructuredTextCode = table.Column<string>(type: "text", nullable: false),
                    Version = table.Column<int>(type: "integer", nullable: false),
                    SavedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ChangeNote = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CodeBlockVersions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CodeBlockVersions_CodeBlocks_CodeBlockId",
                        column: x => x.CodeBlockId,
                        principalTable: "CodeBlocks",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "HardwareTemplates",
                columns: new[] { "Id", "CpuModel", "CreatedAt", "FirmwareVersion", "IoConfiguration", "Manufacturer", "Name", "Vendor" },
                values: new object[,]
                {
                    { new Guid("a1a1a1a1-a1a1-a1a1-a1a1-a1a1a1a1a1a1"), "CPU 1515-2 PN", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "V3.1", "{\"digitalInputs\": 32, \"digitalOutputs\": 32, \"analogInputs\": 8}", "Siemens", "Siemens S7-1500", 0 },
                    { new Guid("b2b2b2b2-b2b2-b2b2-b2b2-b2b2b2b2b2b2"), "PM573-ETH", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "V3.8", "{\"digitalInputs\": 24, \"digitalOutputs\": 24, \"analogInputs\": 4}", "ABB", "ABB AC500", 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_CodeBlocks_ProjectId",
                table: "CodeBlocks",
                column: "ProjectId");

            migrationBuilder.CreateIndex(
                name: "IX_CodeBlockVersions_CodeBlockId",
                table: "CodeBlockVersions",
                column: "CodeBlockId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CodeBlockVersions");

            migrationBuilder.DropTable(
                name: "HardwareTemplates");

            migrationBuilder.DropTable(
                name: "CodeBlocks");

            migrationBuilder.DropTable(
                name: "Projects");
        }
    }
}
