using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModuleService.Migrations
{
    /// <inheritdoc />
    public partial class addcontenuinchapter : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Contenu",
                table: "Chapitres",
                type: "longtext",
                nullable: false)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Contenu",
                table: "Chapitres");
        }
    }
}
