using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGE.Data.Migrations
{
    /// <inheritdoc />
    public partial class SchoolProfileSettings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Description",
                table: "SchoolSettings",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "SchoolSettings",
                type: "varchar(255)",
                maxLength: 255,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "FacebookUrl",
                table: "SchoolSettings",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "InstagramUrl",
                table: "SchoolSettings",
                type: "varchar(500)",
                maxLength: 500,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "SchoolSettings",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "SchoolSettings",
                type: "varchar(200)",
                maxLength: 200,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<int>(
                name: "OrientationStartYear",
                table: "SchoolSettings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "SchoolSettings",
                type: "varchar(50)",
                maxLength: 50,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AddColumn<bool>(
                name: "ProfileCustomized",
                table: "SchoolSettings",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "SchoolYears",
                table: "SchoolSettings",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ShortName",
                table: "SchoolSettings",
                type: "varchar(60)",
                maxLength: 60,
                nullable: true)
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Description",
                table: "SchoolSettings");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "SchoolSettings");

            migrationBuilder.DropColumn(
                name: "FacebookUrl",
                table: "SchoolSettings");

            migrationBuilder.DropColumn(
                name: "InstagramUrl",
                table: "SchoolSettings");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "SchoolSettings");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "SchoolSettings");

            migrationBuilder.DropColumn(
                name: "OrientationStartYear",
                table: "SchoolSettings");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "SchoolSettings");

            migrationBuilder.DropColumn(
                name: "ProfileCustomized",
                table: "SchoolSettings");

            migrationBuilder.DropColumn(
                name: "SchoolYears",
                table: "SchoolSettings");

            migrationBuilder.DropColumn(
                name: "ShortName",
                table: "SchoolSettings");
        }
    }
}
