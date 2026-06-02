using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionIncidents.Migrations
{
    /// <inheritdoc />
    public partial class SynchronizeModels : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ResponsableId",
                table: "Incidents",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TechnicienId",
                table: "Incidents",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_ResponsableId",
                table: "Incidents",
                column: "ResponsableId");

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_TechnicienId",
                table: "Incidents",
                column: "TechnicienId");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_AspNetUsers_ResponsableId",
                table: "Incidents",
                column: "ResponsableId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_AspNetUsers_TechnicienId",
                table: "Incidents",
                column: "TechnicienId",
                principalTable: "AspNetUsers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_AspNetUsers_ResponsableId",
                table: "Incidents");

            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_AspNetUsers_TechnicienId",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_ResponsableId",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_TechnicienId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ResponsableId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "TechnicienId",
                table: "Incidents");
        }
    }
}
