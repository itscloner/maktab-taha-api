using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaktabTaha.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class lifePensionTasvibOnly : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LifePension_OnvaniPage_OnvaniPageId",
                table: "LifePension");

            migrationBuilder.DropIndex(
                name: "IX_LifePension_OnvaniPageId",
                table: "LifePension");

            migrationBuilder.DropColumn(
                name: "OnvaniPageId",
                table: "LifePension");

            migrationBuilder.AlterColumn<int>(
                name: "TasvibId",
                table: "LifePension",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "TasvibDate",
                table: "LifePension",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "TasvibId",
                table: "LifePension",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "TasvibDate",
                table: "LifePension",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<int>(
                name: "OnvaniPageId",
                table: "LifePension",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_LifePension_OnvaniPageId",
                table: "LifePension",
                column: "OnvaniPageId");

            migrationBuilder.AddForeignKey(
                name: "FK_LifePension_OnvaniPage_OnvaniPageId",
                table: "LifePension",
                column: "OnvaniPageId",
                principalTable: "OnvaniPage",
                principalColumn: "Id");
        }
    }
}
