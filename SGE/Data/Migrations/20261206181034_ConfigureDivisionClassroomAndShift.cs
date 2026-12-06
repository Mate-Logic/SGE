using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGE.Data.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureDivisionClassroomAndShift : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AreaId",
                table: "Divisions",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Shift",
                table: "Divisions",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.Sql(@"
UPDATE `Divisions` d
JOIN (
    SELECT `DivisionId`, MIN(`Shift`) AS `Shift`
    FROM `People`
    WHERE `DivisionId` IS NOT NULL AND `Shift` IS NOT NULL
    GROUP BY `DivisionId`
    HAVING COUNT(DISTINCT `Shift`) = 1
) student_shift ON student_shift.`DivisionId` = d.`Id`
SET d.`Shift` = student_shift.`Shift`;");

            migrationBuilder.DropColumn(
                name: "Shift",
                table: "People");

            migrationBuilder.CreateIndex(
                name: "IX_Divisions_AreaId",
                table: "Divisions",
                column: "AreaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Divisions_Areas_AreaId",
                table: "Divisions",
                column: "AreaId",
                principalTable: "Areas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Shift",
                table: "People",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.Sql(@"
UPDATE `People` p
JOIN `Divisions` d ON d.`Id` = p.`DivisionId`
SET p.`Shift` = d.`Shift`;");

            migrationBuilder.DropForeignKey(
                name: "FK_Divisions_Areas_AreaId",
                table: "Divisions");

            migrationBuilder.DropIndex(
                name: "IX_Divisions_AreaId",
                table: "Divisions");

            migrationBuilder.DropColumn(
                name: "AreaId",
                table: "Divisions");

            migrationBuilder.DropColumn(
                name: "Shift",
                table: "Divisions");
        }
    }
}
