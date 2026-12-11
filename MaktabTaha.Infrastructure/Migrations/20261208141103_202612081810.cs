using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaktabTaha.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class _202612081810 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attachment_OnvaniPage_OnvaniPageId",
                table: "Attachment");

            migrationBuilder.DropTable(
                name: "CaseDonorHelps");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "OnvaniPage",
                newName: "CreateDescription");

            migrationBuilder.AlterColumn<int>(
                name: "TasvibStatusId",
                table: "OnvaniPage",
                type: "int",
                nullable: true,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "TasvibReason",
                table: "OnvaniPage",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "ManagerTasvibStatusId",
                table: "OnvaniPage",
                type: "int",
                nullable: true,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "ApproveDescription",
                table: "OnvaniPage",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CaseDonorHelpsOnvani",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OnvaniPageId = table.Column<int>(type: "int", nullable: false),
                    CaseNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RequestTypeId = table.Column<int>(type: "int", nullable: false),
                    MoneyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DonorId = table.Column<int>(type: "int", nullable: false),
                    FromDate = table.Column<DateTime>(type: "Date", nullable: true),
                    ToDate = table.Column<DateTime>(type: "Date", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseDonorHelpsOnvani", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsOnvani_CaseBNF_CaseNumber",
                        column: x => x.CaseNumber,
                        principalTable: "CaseBNF",
                        principalColumn: "CaseNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsOnvani_Donor_DonorId",
                        column: x => x.DonorId,
                        principalTable: "Donor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsOnvani_OnvaniPage_OnvaniPageId",
                        column: x => x.OnvaniPageId,
                        principalTable: "OnvaniPage",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsOnvani_RequestType_RequestTypeId",
                        column: x => x.RequestTypeId,
                        principalTable: "RequestType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CaseDonorHelpsTasvib",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TasvibId = table.Column<int>(type: "int", nullable: false),
                    CaseNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    RequestTypeId = table.Column<int>(type: "int", nullable: false),
                    MoneyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DonorId = table.Column<int>(type: "int", nullable: false),
                    FromDate = table.Column<DateTime>(type: "Date", nullable: true),
                    ToDate = table.Column<DateTime>(type: "Date", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseDonorHelpsTasvib", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsTasvib_CaseBNF_CaseNumber",
                        column: x => x.CaseNumber,
                        principalTable: "CaseBNF",
                        principalColumn: "CaseNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsTasvib_Donor_DonorId",
                        column: x => x.DonorId,
                        principalTable: "Donor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsTasvib_RequestType_RequestTypeId",
                        column: x => x.RequestTypeId,
                        principalTable: "RequestType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseDonorHelpsTasvib_Tasvib_TasvibId",
                        column: x => x.TasvibId,
                        principalTable: "Tasvib",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsOnvani_CaseNumber",
                table: "CaseDonorHelpsOnvani",
                column: "CaseNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsOnvani_DonorId",
                table: "CaseDonorHelpsOnvani",
                column: "DonorId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsOnvani_OnvaniPageId",
                table: "CaseDonorHelpsOnvani",
                column: "OnvaniPageId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsOnvani_RequestTypeId",
                table: "CaseDonorHelpsOnvani",
                column: "RequestTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsTasvib_CaseNumber",
                table: "CaseDonorHelpsTasvib",
                column: "CaseNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsTasvib_DonorId",
                table: "CaseDonorHelpsTasvib",
                column: "DonorId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsTasvib_RequestTypeId",
                table: "CaseDonorHelpsTasvib",
                column: "RequestTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelpsTasvib_TasvibId",
                table: "CaseDonorHelpsTasvib",
                column: "TasvibId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attachment_CaseDonorHelpsTasvib_OnvaniPageId",
                table: "Attachment",
                column: "OnvaniPageId",
                principalTable: "CaseDonorHelpsTasvib",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attachment_CaseDonorHelpsTasvib_OnvaniPageId",
                table: "Attachment");

            migrationBuilder.DropTable(
                name: "CaseDonorHelpsOnvani");

            migrationBuilder.DropTable(
                name: "CaseDonorHelpsTasvib");

            migrationBuilder.DropColumn(
                name: "ApproveDescription",
                table: "OnvaniPage");

            migrationBuilder.RenameColumn(
                name: "CreateDescription",
                table: "OnvaniPage",
                newName: "Description");

            migrationBuilder.AlterColumn<int>(
                name: "TasvibStatusId",
                table: "OnvaniPage",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldDefaultValue: 1);

            migrationBuilder.AlterColumn<string>(
                name: "TasvibReason",
                table: "OnvaniPage",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ManagerTasvibStatusId",
                table: "OnvaniPage",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true,
                oldDefaultValue: 1);

            migrationBuilder.CreateTable(
                name: "CaseDonorHelps",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CaseNumber = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    DonorId = table.Column<int>(type: "int", nullable: false),
                    RequestTypeId = table.Column<int>(type: "int", nullable: false),
                    TasvibId = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FromDate = table.Column<DateTime>(type: "Date", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    MoneyAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ToDate = table.Column<DateTime>(type: "Date", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CaseDonorHelps", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CaseDonorHelps_CaseBNF_CaseNumber",
                        column: x => x.CaseNumber,
                        principalTable: "CaseBNF",
                        principalColumn: "CaseNumber",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseDonorHelps_Donor_DonorId",
                        column: x => x.DonorId,
                        principalTable: "Donor",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_CaseDonorHelps_RequestType_RequestTypeId",
                        column: x => x.RequestTypeId,
                        principalTable: "RequestType",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CaseDonorHelps_Tasvib_TasvibId",
                        column: x => x.TasvibId,
                        principalTable: "Tasvib",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelps_CaseNumber",
                table: "CaseDonorHelps",
                column: "CaseNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelps_DonorId",
                table: "CaseDonorHelps",
                column: "DonorId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelps_RequestTypeId",
                table: "CaseDonorHelps",
                column: "RequestTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_CaseDonorHelps_TasvibId",
                table: "CaseDonorHelps",
                column: "TasvibId");

            migrationBuilder.AddForeignKey(
                name: "FK_Attachment_OnvaniPage_OnvaniPageId",
                table: "Attachment",
                column: "OnvaniPageId",
                principalTable: "OnvaniPage",
                principalColumn: "Id");
        }
    }
}
