using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CorrecionNombreTablaPrimitiveTypeEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrimitiveTypeEntity_NamespaceEntities_BaseNamespaceId",
                table: "PrimitiveTypeEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PrimitiveTypeEntity",
                table: "PrimitiveTypeEntity");

            migrationBuilder.RenameTable(
                name: "PrimitiveTypeEntity",
                newName: "PrimitiveTypeEntities");

            migrationBuilder.RenameIndex(
                name: "IX_PrimitiveTypeEntity_BaseNamespaceId",
                table: "PrimitiveTypeEntities",
                newName: "IX_PrimitiveTypeEntities_BaseNamespaceId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PrimitiveTypeEntities",
                table: "PrimitiveTypeEntities",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PrimitiveTypeEntities_NamespaceEntities_BaseNamespaceId",
                table: "PrimitiveTypeEntities",
                column: "BaseNamespaceId",
                principalTable: "NamespaceEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_PrimitiveTypeEntities_NamespaceEntities_BaseNamespaceId",
                table: "PrimitiveTypeEntities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PrimitiveTypeEntities",
                table: "PrimitiveTypeEntities");

            migrationBuilder.RenameTable(
                name: "PrimitiveTypeEntities",
                newName: "PrimitiveTypeEntity");

            migrationBuilder.RenameIndex(
                name: "IX_PrimitiveTypeEntities_BaseNamespaceId",
                table: "PrimitiveTypeEntity",
                newName: "IX_PrimitiveTypeEntity_BaseNamespaceId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PrimitiveTypeEntity",
                table: "PrimitiveTypeEntity",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PrimitiveTypeEntity_NamespaceEntities_BaseNamespaceId",
                table: "PrimitiveTypeEntity",
                column: "BaseNamespaceId",
                principalTable: "NamespaceEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
