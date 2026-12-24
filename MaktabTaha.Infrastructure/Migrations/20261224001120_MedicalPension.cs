using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaktabTaha.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MedicalPension : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MedicalPension",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TasvibId = table.Column<int>(type: "int", nullable: true),
                    OnvaniPageId = table.Column<int>(type: "int", nullable: true),
                    ApproveDate = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    CaseNumber = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    MonthlyMoneyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StartDate = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    FinishDate = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    MedicalPensionStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NotActiveReason = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalPension", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MedicalPension_CaseBNF_CaseNumber",
                        column: x => x.CaseNumber,
                        principalTable: "CaseBNF",
                        principalColumn: "CaseNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MedicalPension_OnvaniPage_OnvaniPageId",
                        column: x => x.OnvaniPageId,
                        principalTable: "OnvaniPage",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_MedicalPension_Tasvib_TasvibId",
                        column: x => x.TasvibId,
                        principalTable: "Tasvib",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_MedicalPension_CaseNumber",
                table: "MedicalPension",
                column: "CaseNumber");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalPension_OnvaniPageId",
                table: "MedicalPension",
                column: "OnvaniPageId");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalPension_TasvibId",
                table: "MedicalPension",
                column: "TasvibId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MedicalPension");
        }
    }
}
