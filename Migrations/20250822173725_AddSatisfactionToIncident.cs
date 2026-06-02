using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionIncidents.Migrations
{
    /// <inheritdoc />
    public partial class AddSatisfactionToIncident : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Satisfaction",
                table: "Incidents",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Satisfaction",
                table: "Incidents");
        }
    }
}
