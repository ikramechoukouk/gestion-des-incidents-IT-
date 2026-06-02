using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionIncidents.Migrations
{
    /// <inheritdoc />
    public partial class AjoutRoleAUtilisateur : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DefaultPriority",
                table: "AppSettings");

            migrationBuilder.DropColumn(
                name: "DefaultPriorityForLogiciel",
                table: "AppSettings");

            migrationBuilder.DropColumn(
                name: "DefaultPriorityForMateriel",
                table: "AppSettings");

            migrationBuilder.AddColumn<int>(
                name: "Role",
                table: "AspNetUsers",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Role",
                table: "AspNetUsers");

            migrationBuilder.AddColumn<string>(
                name: "DefaultPriority",
                table: "AppSettings",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DefaultPriorityForLogiciel",
                table: "AppSettings",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "DefaultPriorityForMateriel",
                table: "AppSettings",
                type: "text",
                nullable: false,
                defaultValue: "");
        }
    }
}
