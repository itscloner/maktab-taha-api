using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaktabTaha.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class OnvaniPageRequestTypeWithMany : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OnvaniPage_RequestTypeId",
                table: "OnvaniPage");

            migrationBuilder.CreateIndex(
                name: "IX_OnvaniPage_RequestTypeId",
                table: "OnvaniPage",
                column: "RequestTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_OnvaniPage_RequestTypeId",
                table: "OnvaniPage");

            migrationBuilder.CreateIndex(
                name: "IX_OnvaniPage_RequestTypeId",
                table: "OnvaniPage",
                column: "RequestTypeId",
                unique: true);
        }
    }
}
