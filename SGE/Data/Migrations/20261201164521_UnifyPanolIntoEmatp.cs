using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGE.Data.Migrations
{
    /// <summary>
    /// Une el rol Pañol con EMATP y organiza el depósito por orientación:
    /// - EMATP: orientación de su depósito (EmatpOrientationId) y responsabilidad de computadoras (ManagesComputers).
    /// - Items: la orientación dueña (OrientationId) reemplaza al enum Owner (1 = Informática, 2 = Electromecánica).
    /// </summary>
    public partial class UnifyPanolIntoEmatp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "EmatpOrientationId",
                table: "People",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ManagesComputers",
                table: "People",
                type: "tinyint(1)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OrientationId",
                table: "Items",
                type: "int",
                nullable: true);

            // Orientaciones que hacen falta para los datos existentes (las del enum anterior). Igual que en
            // AddDynamicOrientations, solo se crean si se usan, y se buscan por nombre.
            migrationBuilder.Sql(@"
INSERT INTO `Orientations` (`Name`, `IsActive`)
SELECT 'Informática', 1 FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM `Orientations` WHERE `Name` = 'Informática')
  AND (EXISTS (SELECT 1 FROM `Items` WHERE `Owner` = 1) OR EXISTS (SELECT 1 FROM `People` WHERE `TypePerson` = 2));");

            migrationBuilder.Sql(@"
INSERT INTO `Orientations` (`Name`, `IsActive`)
SELECT 'Electromecánica', 1 FROM DUAL
WHERE NOT EXISTS (SELECT 1 FROM `Orientations` WHERE `Name` = 'Electromecánica')
  AND (EXISTS (SELECT 1 FROM `Items` WHERE `Owner` = 2) OR EXISTS (SELECT 1 FROM `People` WHERE `TypePerson` = 3));");

            // Ítems: 1 = Informática, 2 = Electromecánica; sin asignar (0) queda de uso general
            migrationBuilder.Sql(@"
UPDATE `Items` i JOIN `Orientations` o ON o.`Name` = 'Informática'
SET i.`OrientationId` = o.`Id` WHERE i.`Owner` = 1;");

            migrationBuilder.Sql(@"
UPDATE `Items` i JOIN `Orientations` o ON o.`Name` = 'Electromecánica'
SET i.`OrientationId` = o.`Id` WHERE i.`Owner` = 2;");

            // Los EMATP que ya existían manejaban el depósito de Informática y las computadoras: lo conservan
            migrationBuilder.Sql(@"
UPDATE `People` p JOIN `Orientations` o ON o.`Name` = 'Informática'
SET p.`ManagesComputers` = 1, p.`EmatpOrientationId` = o.`Id` WHERE p.`TypePerson` = 2;");

            // Pañol (TypePerson = 3) era el depósito de Electromecánica: pasa a EMATP de esa orientación
            migrationBuilder.Sql(@"
UPDATE `People` p JOIN `Orientations` o ON o.`Name` = 'Electromecánica'
SET p.`TypePerson` = 2, p.`ManagesComputers` = 0, p.`EmatpOrientationId` = o.`Id` WHERE p.`TypePerson` = 3;");

            // Rol de Identity: quien tenía «Panol» pasa a «Ematp». Si el rol Ematp todavía no
            // existe (lo crea InitData al arrancar, después de las migraciones), se crea acá.
            migrationBuilder.Sql(@"
INSERT INTO `AspNetRoles` (`Id`, `Name`, `NormalizedName`, `ConcurrencyStamp`)
SELECT UUID(), 'Ematp', 'EMATP', UUID() FROM DUAL
WHERE EXISTS (SELECT 1 FROM `AspNetRoles` WHERE `NormalizedName` = 'PANOL')
  AND NOT EXISTS (SELECT 1 FROM `AspNetRoles` WHERE `NormalizedName` = 'EMATP');");

            migrationBuilder.Sql(@"
INSERT IGNORE INTO `AspNetUserRoles` (`UserId`, `RoleId`)
SELECT ur.`UserId`, e.`Id`
FROM `AspNetUserRoles` ur
JOIN `AspNetRoles` p ON p.`Id` = ur.`RoleId` AND p.`NormalizedName` = 'PANOL'
JOIN `AspNetRoles` e ON e.`NormalizedName` = 'EMATP';");

            // Cierra las sesiones abiertas de esos usuarios para que tomen el rol nuevo
            migrationBuilder.Sql(@"
UPDATE `AspNetUsers` u
JOIN `AspNetUserRoles` ur ON ur.`UserId` = u.`Id`
JOIN `AspNetRoles` p ON p.`Id` = ur.`RoleId` AND p.`NormalizedName` = 'PANOL'
SET u.`SecurityStamp` = UUID();");

            migrationBuilder.Sql(@"
DELETE ur FROM `AspNetUserRoles` ur
JOIN `AspNetRoles` p ON p.`Id` = ur.`RoleId` AND p.`NormalizedName` = 'PANOL';");

            migrationBuilder.Sql(@"
DELETE FROM `AspNetRoles` WHERE `NormalizedName` = 'PANOL';");

            migrationBuilder.DropColumn(
                name: "Owner",
                table: "Items");

            migrationBuilder.CreateIndex(
                name: "IX_People_EmatpOrientationId",
                table: "People",
                column: "EmatpOrientationId");

            migrationBuilder.CreateIndex(
                name: "IX_Items_OrientationId",
                table: "Items",
                column: "OrientationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Items_Orientations_OrientationId",
                table: "Items",
                column: "OrientationId",
                principalTable: "Orientations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_People_Orientations_EmatpOrientationId",
                table: "People",
                column: "EmatpOrientationId",
                principalTable: "Orientations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Se recupera el enum anterior de los ítems. No se puede saber qué EMATP venían del pañol:
            // quedan como EMATP. El rol «Panol» lo vuelve a crear InitData si se restaura el código anterior.
            migrationBuilder.AddColumn<int>(
                name: "Owner",
                table: "Items",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"
UPDATE `Items` i JOIN `Orientations` o ON o.`Id` = i.`OrientationId`
SET i.`Owner` = CASE o.`Name` WHEN 'Informática' THEN 1 WHEN 'Electromecánica' THEN 2 ELSE 0 END;");

            migrationBuilder.DropForeignKey(
                name: "FK_Items_Orientations_OrientationId",
                table: "Items");

            migrationBuilder.DropForeignKey(
                name: "FK_People_Orientations_EmatpOrientationId",
                table: "People");

            migrationBuilder.DropIndex(
                name: "IX_People_EmatpOrientationId",
                table: "People");

            migrationBuilder.DropIndex(
                name: "IX_Items_OrientationId",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "EmatpOrientationId",
                table: "People");

            migrationBuilder.DropColumn(
                name: "ManagesComputers",
                table: "People");

            migrationBuilder.DropColumn(
                name: "OrientationId",
                table: "Items");
        }
    }
}
