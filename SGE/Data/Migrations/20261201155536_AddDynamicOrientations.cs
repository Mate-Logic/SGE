using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGE.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddDynamicOrientations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OrientationId",
                table: "People",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SchoolYear",
                table: "People",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrientationId",
                table: "Areas",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Orientations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orientations", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            // Datos existentes: el enum anterior tenía 1 = Informática y 2 = Electromecánica.
            // Solo se crean las orientaciones que ya estaban en uso, para que una instalación
            // nueva empiece sin orientaciones y cada escuela cargue las suyas.
            migrationBuilder.Sql(@"
INSERT INTO `Orientations` (`Name`, `IsActive`)
SELECT 'Informática', 1 FROM DUAL WHERE EXISTS (SELECT 1 FROM `Areas` WHERE `AreaGuidance` = 1);");

            migrationBuilder.Sql(@"
INSERT INTO `Orientations` (`Name`, `IsActive`)
SELECT 'Electromecánica', 1 FROM DUAL WHERE EXISTS (SELECT 1 FROM `Areas` WHERE `AreaGuidance` = 2);");

            migrationBuilder.Sql(@"
UPDATE `Areas` a JOIN `Orientations` o ON o.`Name` = 'Informática'
SET a.`OrientationId` = o.`Id` WHERE a.`AreaGuidance` = 1;");

            migrationBuilder.Sql(@"
UPDATE `Areas` a JOIN `Orientations` o ON o.`Name` = 'Electromecánica'
SET a.`OrientationId` = o.`Id` WHERE a.`AreaGuidance` = 2;");

            migrationBuilder.DropColumn(
                name: "AreaGuidance",
                table: "Areas");

            migrationBuilder.CreateIndex(
                name: "IX_People_OrientationId",
                table: "People",
                column: "OrientationId");

            migrationBuilder.CreateIndex(
                name: "IX_Areas_OrientationId",
                table: "Areas",
                column: "OrientationId");

            migrationBuilder.CreateIndex(
                name: "IX_Orientations_Name",
                table: "Orientations",
                column: "Name",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Areas_Orientations_OrientationId",
                table: "Areas",
                column: "OrientationId",
                principalTable: "Orientations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_People_Orientations_OrientationId",
                table: "People",
                column: "OrientationId",
                principalTable: "Orientations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Se recupera el enum anterior para las orientaciones que existían en él
            migrationBuilder.AddColumn<int>(
                name: "AreaGuidance",
                table: "Areas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"
UPDATE `Areas` a JOIN `Orientations` o ON o.`Id` = a.`OrientationId`
SET a.`AreaGuidance` = CASE o.`Name` WHEN 'Informática' THEN 1 WHEN 'Electromecánica' THEN 2 ELSE 0 END;");

            migrationBuilder.DropForeignKey(
                name: "FK_Areas_Orientations_OrientationId",
                table: "Areas");

            migrationBuilder.DropForeignKey(
                name: "FK_People_Orientations_OrientationId",
                table: "People");

            migrationBuilder.DropTable(
                name: "Orientations");

            migrationBuilder.DropIndex(
                name: "IX_People_OrientationId",
                table: "People");

            migrationBuilder.DropIndex(
                name: "IX_Areas_OrientationId",
                table: "Areas");

            migrationBuilder.DropColumn(
                name: "OrientationId",
                table: "People");

            migrationBuilder.DropColumn(
                name: "SchoolYear",
                table: "People");

            migrationBuilder.DropColumn(
                name: "OrientationId",
                table: "Areas");

        }
    }
}
