using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGE.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddSchoolYearsDivisionsAndPreceptorAssignments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SchoolYears",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Number = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SchoolYears", x => x.Id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Divisions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    SchoolYearId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Divisions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Divisions_SchoolYears_SchoolYearId",
                        column: x => x.SchoolYearId,
                        principalTable: "SchoolYears",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "DivisionPreceptorAssignments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    DivisionId = table.Column<int>(type: "int", nullable: false),
                    PreceptorId = table.Column<string>(type: "varchar(255)", nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Role = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DivisionPreceptorAssignments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DivisionPreceptorAssignments_Divisions_DivisionId",
                        column: x => x.DivisionId,
                        principalTable: "Divisions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DivisionPreceptorAssignments_People_PreceptorId",
                        column: x => x.PreceptorId,
                        principalTable: "People",
                        principalColumn: "PersonId",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "SchoolYearId",
                table: "People",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DivisionId",
                table: "People",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(@"
INSERT INTO `SchoolYears` (`Number`)
SELECT DISTINCT `SchoolYear` FROM `People` WHERE `SchoolYear` IS NOT NULL;");

            migrationBuilder.Sql(@"
INSERT INTO `Divisions` (`Name`, `SchoolYearId`)
SELECT MIN(TRIM(p.`Division`)), y.`Id`
FROM `People` p
JOIN `SchoolYears` y ON y.`Number` = p.`SchoolYear`
WHERE p.`SchoolYear` IS NOT NULL
  AND p.`Division` IS NOT NULL
  AND TRIM(p.`Division`) <> ''
GROUP BY y.`Id`, UPPER(TRIM(p.`Division`));");

            migrationBuilder.Sql(@"
UPDATE `People` p
JOIN `SchoolYears` y ON y.`Number` = p.`SchoolYear`
SET p.`SchoolYearId` = y.`Id`
WHERE p.`SchoolYear` IS NOT NULL;");

            migrationBuilder.Sql(@"
UPDATE `People` p
JOIN `SchoolYears` y ON y.`Number` = p.`SchoolYear`
JOIN `Divisions` d ON d.`SchoolYearId` = y.`Id` AND UPPER(d.`Name`) = UPPER(TRIM(p.`Division`))
SET p.`DivisionId` = d.`Id`
WHERE p.`SchoolYear` IS NOT NULL
  AND p.`Division` IS NOT NULL
  AND TRIM(p.`Division`) <> '';");

            migrationBuilder.CreateIndex(
                name: "IX_People_DivisionId",
                table: "People",
                column: "DivisionId");

            migrationBuilder.CreateIndex(
                name: "IX_People_SchoolYearId",
                table: "People",
                column: "SchoolYearId");

            migrationBuilder.CreateIndex(
                name: "IX_DivisionPreceptorAssignments_DivisionId_Role_StartDate",
                table: "DivisionPreceptorAssignments",
                columns: new[] { "DivisionId", "Role", "StartDate" });

            migrationBuilder.CreateIndex(
                name: "IX_DivisionPreceptorAssignments_PreceptorId",
                table: "DivisionPreceptorAssignments",
                column: "PreceptorId");

            migrationBuilder.CreateIndex(
                name: "IX_Divisions_SchoolYearId_Name",
                table: "Divisions",
                columns: new[] { "SchoolYearId", "Name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SchoolYears_Number",
                table: "SchoolYears",
                column: "Number",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_People_Divisions_DivisionId",
                table: "People",
                column: "DivisionId",
                principalTable: "Divisions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_People_SchoolYears_SchoolYearId",
                table: "People",
                column: "SchoolYearId",
                principalTable: "SchoolYears",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.DropColumn(
                name: "Division",
                table: "People");

            migrationBuilder.DropColumn(
                name: "SchoolYear",
                table: "People");

            migrationBuilder.DropColumn(
                name: "SchoolYears",
                table: "SchoolSettings");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SchoolYear",
                table: "People",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Division",
                table: "People",
                type: "varchar(10)",
                maxLength: 10,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "SchoolYears",
                table: "SchoolSettings",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(@"
UPDATE `People` p
LEFT JOIN `SchoolYears` y ON y.`Id` = p.`SchoolYearId`
LEFT JOIN `Divisions` d ON d.`Id` = p.`DivisionId`
SET p.`SchoolYear` = y.`Number`, p.`Division` = d.`Name`;");

            migrationBuilder.Sql(@"
UPDATE `SchoolSettings`
SET `SchoolYears` = (SELECT MAX(`Number`) FROM `SchoolYears`);");

            migrationBuilder.DropForeignKey(
                name: "FK_People_Divisions_DivisionId",
                table: "People");

            migrationBuilder.DropForeignKey(
                name: "FK_People_SchoolYears_SchoolYearId",
                table: "People");

            migrationBuilder.DropTable(
                name: "DivisionPreceptorAssignments");

            migrationBuilder.DropTable(
                name: "Divisions");

            migrationBuilder.DropTable(
                name: "SchoolYears");

            migrationBuilder.DropIndex(
                name: "IX_People_DivisionId",
                table: "People");

            migrationBuilder.DropIndex(
                name: "IX_People_SchoolYearId",
                table: "People");

            migrationBuilder.DropColumn(
                name: "DivisionId",
                table: "People");

            migrationBuilder.DropColumn(
                name: "SchoolYearId",
                table: "People");
        }
    }
}
