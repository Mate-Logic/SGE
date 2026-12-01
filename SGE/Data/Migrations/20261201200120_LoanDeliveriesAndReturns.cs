using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SGE.Data.Migrations
{
    /// <inheritdoc />
    public partial class LoanDeliveriesAndReturns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Quantity",
                table: "Loans",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "LoanAssets",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    LoanId = table.Column<int>(type: "int", nullable: false),
                    NetbookId = table.Column<int>(type: "int", nullable: true),
                    ItemId = table.Column<int>(type: "int", nullable: true),
                    DeliveredAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ReturnedAt = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    ReturnReason = table.Column<int>(type: "int", nullable: true),
                    ReturnNote = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    WasSwapped = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    RequestId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoanAssets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoanAssets_ComputerRequests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "ComputerRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_LoanAssets_Computers_NetbookId",
                        column: x => x.NetbookId,
                        principalTable: "Computers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LoanAssets_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LoanAssets_Loans_LoanId",
                        column: x => x.LoanId,
                        principalTable: "Loans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "LoanEvents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    LoanId = table.Column<int>(type: "int", nullable: false),
                    Type = table.Column<int>(type: "int", nullable: false),
                    At = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    PerformedById = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    PerformedByName = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    Detail = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    RequestId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoanEvents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LoanEvents_ComputerRequests_RequestId",
                        column: x => x.RequestId,
                        principalTable: "ComputerRequests",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_LoanEvents_Loans_LoanId",
                        column: x => x.LoanId,
                        principalTable: "Loans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Loans_RequiredDate_Status",
                table: "Loans",
                columns: new[] { "RequiredDate", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_LoanAssets_ItemId_ReturnedAt",
                table: "LoanAssets",
                columns: new[] { "ItemId", "ReturnedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_LoanAssets_LoanId",
                table: "LoanAssets",
                column: "LoanId");

            migrationBuilder.CreateIndex(
                name: "IX_LoanAssets_NetbookId_ReturnedAt",
                table: "LoanAssets",
                columns: new[] { "NetbookId", "ReturnedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_LoanAssets_RequestId",
                table: "LoanAssets",
                column: "RequestId");

            migrationBuilder.CreateIndex(
                name: "IX_LoanEvents_LoanId",
                table: "LoanEvents",
                column: "LoanId");

            migrationBuilder.CreateIndex(
                name: "IX_LoanEvents_RequestId",
                table: "LoanEvents",
                column: "RequestId");

            // ---------- Préstamos existentes → nuevo registro ----------
            // Netbooks: la cantidad reservada es la cantidad de netbooks que tenía el préstamo
            migrationBuilder.Sql(@"UPDATE `Loans` l SET l.`Quantity` = (SELECT COUNT(*) FROM `Netbook_NetbookLoan` j WHERE j.`LoanId` = l.`Id`) WHERE l.`Type` = 1;");

            // Reservas de hoy en adelante: siguen reservadas. Los objetos se conservan reservados; las
            // netbooks se eligen al entregar (queda la cantidad).
            migrationBuilder.Sql(@"INSERT INTO `LoanAssets` (`LoanId`, `ItemId`, `WasSwapped`)
                SELECT j.`LoanId`, j.`ItemId`, 0 FROM `Item_ItemLoan` j JOIN `Loans` l ON l.`Id` = j.`LoanId`
                WHERE l.`Status` = 0 AND l.`RequiredDate` >= CURDATE();");

            // El resto (ya pasaron o ya estaban entregados): entregados y devueltos en su horario
            migrationBuilder.Sql(@"INSERT INTO `LoanAssets` (`LoanId`, `NetbookId`, `DeliveredAt`, `ReturnedAt`, `ReturnReason`, `WasSwapped`)
                SELECT j.`LoanId`, j.`Netbookid`, TIMESTAMP(l.`RequiredDate`, l.`StartTime`), TIMESTAMP(l.`RequiredDate`, l.`FinishTime`), 0, 0
                FROM `Netbook_NetbookLoan` j JOIN `Loans` l ON l.`Id` = j.`LoanId`
                WHERE NOT (l.`Status` = 0 AND l.`RequiredDate` >= CURDATE());");
            migrationBuilder.Sql(@"INSERT INTO `LoanAssets` (`LoanId`, `ItemId`, `DeliveredAt`, `ReturnedAt`, `ReturnReason`, `WasSwapped`)
                SELECT j.`LoanId`, j.`ItemId`, TIMESTAMP(l.`RequiredDate`, l.`StartTime`), TIMESTAMP(l.`RequiredDate`, l.`FinishTime`), 0, 0
                FROM `Item_ItemLoan` j JOIN `Loans` l ON l.`Id` = j.`LoanId`
                WHERE NOT (l.`Status` = 0 AND l.`RequiredDate` >= CURDATE());");
            migrationBuilder.Sql(@"UPDATE `Loans` SET `Status` = 2 WHERE NOT (`Status` = 0 AND `RequiredDate` >= CURDATE());");

            // Historial: la reserva de cada préstamo y el cierre de los que pasaron
            migrationBuilder.Sql(@"INSERT INTO `LoanEvents` (`LoanId`, `Type`, `At`, `PerformedById`, `PerformedByName`, `Detail`)
                SELECT l.`Id`, 0, l.`SubmitDate`, l.`ProfessorId`, COALESCE(CONCAT(p.`Name`, ' ', p.`Surname`), ''), 'Registrado antes del historial de préstamos'
                FROM `Loans` l LEFT JOIN `People` p ON p.`PersonId` = l.`ProfessorId`;");
            migrationBuilder.Sql(@"INSERT INTO `LoanEvents` (`LoanId`, `Type`, `At`, `PerformedByName`, `Detail`)
                SELECT l.`Id`, 4, TIMESTAMP(l.`RequiredDate`, l.`FinishTime`), 'Sistema', 'Cerrado al pasar al nuevo registro de préstamos (antes no se registraban la entrega ni la devolución)'
                FROM `Loans` l WHERE l.`Status` = 2;");

            // Ahora sí: las tablas de relación viejas y la disponibilidad fija de las netbooks
            migrationBuilder.DropTable(
                name: "Item_ItemLoan");

            migrationBuilder.DropTable(
                name: "Netbook_NetbookLoan");

            migrationBuilder.DropColumn(
                name: "IsAvailable",
                table: "Computers");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LoanAssets");

            migrationBuilder.DropTable(
                name: "LoanEvents");

            migrationBuilder.DropIndex(
                name: "IX_Loans_RequiredDate_Status",
                table: "Loans");

            migrationBuilder.DropColumn(
                name: "Quantity",
                table: "Loans");

            migrationBuilder.AddColumn<bool>(
                name: "IsAvailable",
                table: "Computers",
                type: "tinyint(1)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Item_ItemLoan",
                columns: table => new
                {
                    ItemId = table.Column<int>(type: "int", nullable: false),
                    LoanId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Item_ItemLoan", x => new { x.ItemId, x.LoanId });
                    table.ForeignKey(
                        name: "FK_Item_ItemLoan_Items_ItemId",
                        column: x => x.ItemId,
                        principalTable: "Items",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Item_ItemLoan_Loans_LoanId",
                        column: x => x.LoanId,
                        principalTable: "Loans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Netbook_NetbookLoan",
                columns: table => new
                {
                    LoanId = table.Column<int>(type: "int", nullable: false),
                    Netbookid = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Netbook_NetbookLoan", x => new { x.LoanId, x.Netbookid });
                    table.ForeignKey(
                        name: "FK_Netbook_NetbookLoan_Computers_Netbookid",
                        column: x => x.Netbookid,
                        principalTable: "Computers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Netbook_NetbookLoan_Loans_LoanId",
                        column: x => x.LoanId,
                        principalTable: "Loans",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_Item_ItemLoan_LoanId",
                table: "Item_ItemLoan",
                column: "LoanId");

            migrationBuilder.CreateIndex(
                name: "IX_Netbook_NetbookLoan_Netbookid",
                table: "Netbook_NetbookLoan",
                column: "Netbookid");
        }
    }
}
