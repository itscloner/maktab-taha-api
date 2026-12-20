using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaktabTaha.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Changes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attachment_CaseDonorHelpsTasvib_OnvaniPageId",
                table: "Attachment");

            migrationBuilder.AlterColumn<int>(
                name: "OnvaniPageId",
                table: "Attachment",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Attachment_OnvaniPage_OnvaniPageId",
                table: "Attachment",
                column: "OnvaniPageId",
                principalTable: "OnvaniPage",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attachment_OnvaniPage_OnvaniPageId",
                table: "Attachment");

            migrationBuilder.AlterColumn<int>(
                name: "OnvaniPageId",
                table: "Attachment",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Attachment_CaseDonorHelpsTasvib_OnvaniPageId",
                table: "Attachment",
                column: "OnvaniPageId",
                principalTable: "CaseDonorHelpsTasvib",
                principalColumn: "Id");
        }
    }
}
