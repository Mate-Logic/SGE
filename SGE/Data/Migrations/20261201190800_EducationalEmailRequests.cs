using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGE.Data.Migrations
{
    /// <inheritdoc />
    public partial class EducationalEmailRequests : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Las solicitudes de cuenta viejas eran anónimas (datos copiados, sin persona asociada) y no
            // se pueden relacionar con quien las pidió: se eliminan. El tipo 3 es la solicitud de correo
            // educativo (TypeRequest.EducationalEmailRequest).
            migrationBuilder.Sql("DELETE FROM `ComputerRequests` WHERE `Type` = 3;");

            migrationBuilder.DropColumn(
                name: "DNI",
                table: "ComputerRequests");

            migrationBuilder.DropColumn(
                name: "SchoolDivision",
                table: "ComputerRequests");

            migrationBuilder.DropColumn(
                name: "SchoolYear",
                table: "ComputerRequests");

            migrationBuilder.DropColumn(
                name: "StudentEmail",
                table: "ComputerRequests");

            migrationBuilder.DropColumn(
                name: "StudentName",
                table: "ComputerRequests");

            migrationBuilder.DropColumn(
                name: "StudentSurname",
                table: "ComputerRequests");

            migrationBuilder.AddColumn<string>(
                name: "Division",
                table: "People",
                type: "varchar(10)",
                maxLength: 10,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "EducationalEmail",
                table: "People",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "RequesterId",
                table: "ComputerRequests",
                type: "varchar(255)",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SchoolSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    EducationalEmailRequestsEnabled = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolSettings", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_ComputerRequests_RequesterId",
                table: "ComputerRequests",
                column: "RequesterId");

            migrationBuilder.AddForeignKey(
                name: "FK_ComputerRequests_People_RequesterId",
                table: "ComputerRequests",
                column: "RequesterId",
                principalTable: "People",
                principalColumn: "PersonId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ComputerRequests_People_RequesterId",
                table: "ComputerRequests");

            migrationBuilder.DropTable(
                name: "SchoolSettings");

            migrationBuilder.DropIndex(
                name: "IX_ComputerRequests_RequesterId",
                table: "ComputerRequests");

            migrationBuilder.DropColumn(
                name: "Division",
                table: "People");

            migrationBuilder.DropColumn(
                name: "EducationalEmail",
                table: "People");

            migrationBuilder.DropColumn(
                name: "RequesterId",
                table: "ComputerRequests");

            migrationBuilder.AddColumn<int>(
                name: "DNI",
                table: "ComputerRequests",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SchoolDivision",
                table: "ComputerRequests",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "SchoolYear",
                table: "ComputerRequests",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "StudentEmail",
                table: "ComputerRequests",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "StudentName",
                table: "ComputerRequests",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "StudentSurname",
                table: "ComputerRequests",
                type: "longtext",
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }
    }
}
