using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814

namespace AutomationPortalApi.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AutomationTools",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                    Category = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Url = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    IsActive = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AutomationTools", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Username = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false, collation: "NOCASE"),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    Role = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ToolAccesses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ToolId = table.Column<int>(type: "INTEGER", nullable: false),
                    UserId = table.Column<int>(type: "INTEGER", nullable: false),
                    GrantedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ToolAccesses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ToolAccesses_AutomationTools_ToolId",
                        column: x => x.ToolId,
                        principalTable: "AutomationTools",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ToolAccesses_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "AutomationTools",
                columns: new[] { "Id", "Category", "Description", "IsActive", "Name", "SortOrder", "Url" },
                values: new object[,]
                {
                    { 1, "Training", "Upload file Excel biaya training lalu direkap per kategori.", true, "Upload Biaya Training", 1, "https://example.com/tools/training-cost" },
                    { 2, "Training", "Menghitung total mandays training per karyawan dari file upload.", true, "Rekap Mandays", 2, "https://example.com/tools/mandays" },
                    { 3, "Dokumen", "Penomoran dan pencatatan dokumen keluar masuk.", true, "Register Dokumen", 1, "https://example.com/tools/document-register" },
                    { 4, "Event", "Check-in peserta acara dengan scan QR code.", true, "Scan Boarding Pass", 1, "https://example.com/tools/boarding-pass" },
                    { 5, "Laporan", "Membuat slide laporan otomatis dari data Excel.", false, "Excel ke PPTX", 1, "https://example.com/tools/xlsx-to-pptx" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ToolAccesses_ToolId_UserId",
                table: "ToolAccesses",
                columns: new[] { "ToolId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ToolAccesses_UserId",
                table: "ToolAccesses",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ToolAccesses");

            migrationBuilder.DropTable(
                name: "AutomationTools");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
