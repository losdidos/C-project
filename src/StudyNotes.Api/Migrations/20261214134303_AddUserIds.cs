using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StudyNotes.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddUserIds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Pdfs",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Notebooks",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Pdfs");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Notebooks");
        }
    }
}
