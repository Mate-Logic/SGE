using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGE.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAreaDimensions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Length",
                table: "Areas",
                type: "decimal(6,2)",
                precision: 6,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Width",
                table: "Areas",
                type: "decimal(6,2)",
                precision: 6,
                scale: 2,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Length",
                table: "Areas");

            migrationBuilder.DropColumn(
                name: "Width",
                table: "Areas");
        }
    }
}
