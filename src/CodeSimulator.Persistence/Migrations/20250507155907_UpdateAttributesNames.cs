using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAttributesNames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttributeEntities_DataTypeEntities_ClassId",
                table: "AttributeEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_MethodEntities_DataTypeEntities_ClassId",
                table: "MethodEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_ParameterEntities_MethodEntities_MethodId",
                table: "ParameterEntities");

            migrationBuilder.RenameColumn(
                name: "MethodId",
                table: "ParameterEntities",
                newName: "MethodAssociatedId");

            migrationBuilder.RenameIndex(
                name: "IX_ParameterEntities_MethodId",
                table: "ParameterEntities",
                newName: "IX_ParameterEntities_MethodAssociatedId");

            migrationBuilder.RenameColumn(
                name: "ClassId",
                table: "MethodEntities",
                newName: "ClassAssociatedId");

            migrationBuilder.RenameIndex(
                name: "IX_MethodEntities_ClassId",
                table: "MethodEntities",
                newName: "IX_MethodEntities_ClassAssociatedId");

            migrationBuilder.RenameColumn(
                name: "InvokationType",
                table: "MethodAssociations",
                newName: "InvocationType");

            migrationBuilder.RenameColumn(
                name: "ClassId",
                table: "AttributeEntities",
                newName: "ClassAssociatedId");

            migrationBuilder.RenameIndex(
                name: "IX_AttributeEntities_ClassId",
                table: "AttributeEntities",
                newName: "IX_AttributeEntities_ClassAssociatedId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttributeEntities_DataTypeEntities_ClassAssociatedId",
                table: "AttributeEntities",
                column: "ClassAssociatedId",
                principalTable: "DataTypeEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MethodEntities_DataTypeEntities_ClassAssociatedId",
                table: "MethodEntities",
                column: "ClassAssociatedId",
                principalTable: "DataTypeEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ParameterEntities_MethodEntities_MethodAssociatedId",
                table: "ParameterEntities",
                column: "MethodAssociatedId",
                principalTable: "MethodEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttributeEntities_DataTypeEntities_ClassAssociatedId",
                table: "AttributeEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_MethodEntities_DataTypeEntities_ClassAssociatedId",
                table: "MethodEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_ParameterEntities_MethodEntities_MethodAssociatedId",
                table: "ParameterEntities");

            migrationBuilder.RenameColumn(
                name: "MethodAssociatedId",
                table: "ParameterEntities",
                newName: "MethodId");

            migrationBuilder.RenameIndex(
                name: "IX_ParameterEntities_MethodAssociatedId",
                table: "ParameterEntities",
                newName: "IX_ParameterEntities_MethodId");

            migrationBuilder.RenameColumn(
                name: "ClassAssociatedId",
                table: "MethodEntities",
                newName: "ClassId");

            migrationBuilder.RenameIndex(
                name: "IX_MethodEntities_ClassAssociatedId",
                table: "MethodEntities",
                newName: "IX_MethodEntities_ClassId");

            migrationBuilder.RenameColumn(
                name: "InvocationType",
                table: "MethodAssociations",
                newName: "InvokationType");

            migrationBuilder.RenameColumn(
                name: "ClassAssociatedId",
                table: "AttributeEntities",
                newName: "ClassId");

            migrationBuilder.RenameIndex(
                name: "IX_AttributeEntities_ClassAssociatedId",
                table: "AttributeEntities",
                newName: "IX_AttributeEntities_ClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttributeEntities_DataTypeEntities_ClassId",
                table: "AttributeEntities",
                column: "ClassId",
                principalTable: "DataTypeEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MethodEntities_DataTypeEntities_ClassId",
                table: "MethodEntities",
                column: "ClassId",
                principalTable: "DataTypeEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ParameterEntities_MethodEntities_MethodId",
                table: "ParameterEntities",
                column: "MethodId",
                principalTable: "MethodEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
