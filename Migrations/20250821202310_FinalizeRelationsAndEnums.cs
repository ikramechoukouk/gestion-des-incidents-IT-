using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionIncidents.Migrations
{
    /// <inheritdoc />
    public partial class FinalizeRelationsAndEnums : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Incidents_AspNetUsers_ResponsableId",
                table: "Incidents");

            migrationBuilder.DropIndex(
                name: "IX_Incidents_ResponsableId",
                table: "Incidents");

            migrationBuilder.DropColumn(
                name: "ResponsableId",
                table: "Incidents");

            migrationBuilder.RenameColumn(
                name: "Discriminator",
                table: "AspNetUsers",
                newName: "UserType");

            migrationBuilder.AlterColumn<string>(
                name: "Statut",
                table: "Incidents",
                type: "text",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<string>(
                name: "Rapport",
                table: "Incidents",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Priorite",
                table: "Incidents",
                type: "text",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserType",
                table: "AspNetUsers",
                newName: "Discriminator");

            migrationBuilder.AlterColumn<int>(
                name: "Statut",
                table: "Incidents",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "Rapport",
                table: "Incidents",
                type: "text",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "Priorite",
                table: "Incidents",
                type: "integer",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<int>(
                name: "ResponsableId",
                table: "Incidents",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Incidents_ResponsableId",
                table: "Incidents",
                column: "ResponsableId");

            migrationBuilder.AddForeignKey(
                name: "FK_Incidents_AspNetUsers_ResponsableId",
                table: "Incidents",
                column: "ResponsableId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }
    }
}
