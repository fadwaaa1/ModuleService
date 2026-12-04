using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ModuleService.Migrations
{
    /// <inheritdoc />
    public partial class RenameModuleToCours : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Chapitres_Modules_ModuleId",
                table: "Chapitres");

            migrationBuilder.DropIndex(
                name: "IX_Chapitres_ModuleId",
                table: "Chapitres");

            migrationBuilder.RenameTable(
                name: "Modules",
                newName: "Cours");

            migrationBuilder.RenameColumn(
                name: "ModuleId",
                table: "Chapitres",
                newName: "CoursId");

            migrationBuilder.AddColumn<long>(
                name: "IdModule",
                table: "Cours",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_Chapitres_CoursId",
                table: "Chapitres",
                column: "CoursId");

            migrationBuilder.AddForeignKey(
                name: "FK_Chapitres_Cours_CoursId",
                table: "Chapitres",
                column: "CoursId",
                principalTable: "Cours",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Chapitres_Cours_CoursId",
                table: "Chapitres");

            migrationBuilder.DropIndex(
                name: "IX_Chapitres_CoursId",
                table: "Chapitres");

            migrationBuilder.DropColumn(
                name: "IdModule",
                table: "Cours");

            migrationBuilder.RenameColumn(
                name: "CoursId",
                table: "Chapitres",
                newName: "ModuleId");

            migrationBuilder.RenameTable(
                name: "Cours",
                newName: "Modules");

            migrationBuilder.CreateIndex(
                name: "IX_Chapitres_ModuleId",
                table: "Chapitres",
                column: "ModuleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Chapitres_Modules_ModuleId",
                table: "Chapitres",
                column: "ModuleId",
                principalTable: "Modules",
                principalColumn: "Id");
        }
    }
}
