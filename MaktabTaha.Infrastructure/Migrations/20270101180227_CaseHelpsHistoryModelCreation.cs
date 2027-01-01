using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaktabTaha.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CaseHelpsHistoryModelCreation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CaseHelpsHistoryId",
                table: "Attachment",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CaseHelpsHistory",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseNumber = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    RequestTypeId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    EndDate = table.Column<string>(type: "varchar(10)", maxLength: 10, nullable: false),
                    MonthlyMoneyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    AllMoneyAmounts = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CaseHelpsHistoryStatus = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseHelpsHistory", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseHelpsHistory_CaseBNF_CaseNumber",
                        column: x => x.CaseNumber,
                        principalTable: "CaseBNF",
                        principalColumn: "CaseNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseHelpsHistory_RequestType_RequestTypeId",
                        column: x => x.RequestTypeId,
                        principalTable: "RequestType",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attachment_CaseHelpsHistoryId",
                table: "Attachment",
                column: "CaseHelpsHistoryId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseHelpsHistory_CaseNumber",
                table: "CaseHelpsHistory",
                column: "CaseNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CaseHelpsHistory_RequestTypeId",
                table: "CaseHelpsHistory",
                column: "RequestTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attachment_CaseHelpsHistory_CaseHelpsHistoryId",
                table: "Attachment",
                column: "CaseHelpsHistoryId",
                principalTable: "CaseHelpsHistory",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attachment_CaseHelpsHistory_CaseHelpsHistoryId",
                table: "Attachment");

            migrationBuilder.DropTable(
                name: "CaseHelpsHistory");

            migrationBuilder.DropIndex(
                name: "IX_Attachment_CaseHelpsHistoryId",
                table: "Attachment");

            migrationBuilder.DropColumn(
                name: "CaseHelpsHistoryId",
                table: "Attachment");
        }
    }
}
