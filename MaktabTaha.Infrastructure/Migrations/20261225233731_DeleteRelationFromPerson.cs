using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MaktabTaha.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DeleteRelationFromPerson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Person_Relation_RelationId",
                table: "Person");

            migrationBuilder.DropIndex(
                name: "IX_Person_RelationId",
                table: "Person");

            migrationBuilder.DropColumn(
                name: "RelationId",
                table: "Person");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RelationId",
                table: "Person",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Person_RelationId",
                table: "Person",
                column: "RelationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Person_Relation_RelationId",
                table: "Person",
                column: "RelationId",
                principalTable: "Relation",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
