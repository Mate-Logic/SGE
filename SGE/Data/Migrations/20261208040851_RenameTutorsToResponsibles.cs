using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGE.Data.Migrations
{
    /// <summary>
    /// «Tutor» pasa a ser «Responsable»: se renombran la tabla de vínculos y su columna (conservando
    /// los datos), se agregan el nivel y el parentesco de cada vínculo y se renombra el rol.
    /// </summary>
    public partial class RenameTutorsToResponsibles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentTutors_People_StudentId",
                table: "StudentTutors");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentTutors_People_TutorId",
                table: "StudentTutors");

            migrationBuilder.RenameTable(
                name: "StudentTutors",
                newName: "StudentResponsibles");

            migrationBuilder.RenameColumn(
                name: "TutorId",
                table: "StudentResponsibles",
                newName: "ResponsibleId");

            migrationBuilder.RenameIndex(
                name: "IX_StudentTutors_TutorId",
                table: "StudentResponsibles",
                newName: "IX_StudentResponsibles_ResponsibleId");

            // Los vínculos que ya existían eran de tutores: quedan como tutor legal y «Otro familiar»
            migrationBuilder.AddColumn<int>(
                name: "Level",
                table: "StudentResponsibles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Relationship",
                table: "StudentResponsibles",
                type: "int",
                nullable: false,
                defaultValue: 5);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentResponsibles_People_ResponsibleId",
                table: "StudentResponsibles",
                column: "ResponsibleId",
                principalTable: "People",
                principalColumn: "PersonId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentResponsibles_People_StudentId",
                table: "StudentResponsibles",
                column: "StudentId",
                principalTable: "People",
                principalColumn: "PersonId",
                onDelete: ReferentialAction.Cascade);

            // El rol conserva su Id, así que los usuarios que lo tenían pasan a ser responsables
            migrationBuilder.Sql(
                "UPDATE `AspNetRoles` SET `Name` = 'Responsable', `NormalizedName` = 'RESPONSABLE' WHERE `NormalizedName` = 'TUTOR';");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                "UPDATE `AspNetRoles` SET `Name` = 'Tutor', `NormalizedName` = 'TUTOR' WHERE `NormalizedName` = 'RESPONSABLE';");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentResponsibles_People_ResponsibleId",
                table: "StudentResponsibles");

            migrationBuilder.DropForeignKey(
                name: "FK_StudentResponsibles_People_StudentId",
                table: "StudentResponsibles");

            migrationBuilder.DropColumn(
                name: "Level",
                table: "StudentResponsibles");

            migrationBuilder.DropColumn(
                name: "Relationship",
                table: "StudentResponsibles");

            migrationBuilder.RenameIndex(
                name: "IX_StudentResponsibles_ResponsibleId",
                table: "StudentResponsibles",
                newName: "IX_StudentTutors_TutorId");

            migrationBuilder.RenameColumn(
                name: "ResponsibleId",
                table: "StudentResponsibles",
                newName: "TutorId");

            migrationBuilder.RenameTable(
                name: "StudentResponsibles",
                newName: "StudentTutors");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentTutors_People_StudentId",
                table: "StudentTutors",
                column: "StudentId",
                principalTable: "People",
                principalColumn: "PersonId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_StudentTutors_People_TutorId",
                table: "StudentTutors",
                column: "TutorId",
                principalTable: "People",
                principalColumn: "PersonId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
