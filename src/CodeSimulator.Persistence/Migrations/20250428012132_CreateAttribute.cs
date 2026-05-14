using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateAttribute : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttributeEntity_DataTypeEntities_ClassEntityId",
                table: "AttributeEntity");

            migrationBuilder.DropForeignKey(
                name: "FK_AttributeEntity_DataTypeEntities_DataTypeId",
                table: "AttributeEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AttributeEntity",
                table: "AttributeEntity");

            migrationBuilder.DropIndex(
                name: "IX_AttributeEntity_ClassEntityId",
                table: "AttributeEntity");

            migrationBuilder.DropColumn(
                name: "ClassEntityId",
                table: "AttributeEntity");

            migrationBuilder.RenameTable(
                name: "AttributeEntity",
                newName: "AttributeEntities");

            migrationBuilder.RenameIndex(
                name: "IX_AttributeEntity_DataTypeId",
                table: "AttributeEntities",
                newName: "IX_AttributeEntities_DataTypeId");

            migrationBuilder.AddColumn<Guid>(
                name: "ClassId",
                table: "AttributeEntities",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_AttributeEntities",
                table: "AttributeEntities",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_AttributeEntities_ClassId",
                table: "AttributeEntities",
                column: "ClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttributeEntities_DataTypeEntities_ClassId",
                table: "AttributeEntities",
                column: "ClassId",
                principalTable: "DataTypeEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AttributeEntities_DataTypeEntities_DataTypeId",
                table: "AttributeEntities",
                column: "DataTypeId",
                principalTable: "DataTypeEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttributeEntities_DataTypeEntities_ClassId",
                table: "AttributeEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_AttributeEntities_DataTypeEntities_DataTypeId",
                table: "AttributeEntities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_AttributeEntities",
                table: "AttributeEntities");

            migrationBuilder.DropIndex(
                name: "IX_AttributeEntities_ClassId",
                table: "AttributeEntities");

            migrationBuilder.DropColumn(
                name: "ClassId",
                table: "AttributeEntities");

            migrationBuilder.RenameTable(
                name: "AttributeEntities",
                newName: "AttributeEntity");

            migrationBuilder.RenameIndex(
                name: "IX_AttributeEntities_DataTypeId",
                table: "AttributeEntity",
                newName: "IX_AttributeEntity_DataTypeId");

            migrationBuilder.AddColumn<Guid>(
                name: "ClassEntityId",
                table: "AttributeEntity",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_AttributeEntity",
                table: "AttributeEntity",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_AttributeEntity_ClassEntityId",
                table: "AttributeEntity",
                column: "ClassEntityId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttributeEntity_DataTypeEntities_ClassEntityId",
                table: "AttributeEntity",
                column: "ClassEntityId",
                principalTable: "DataTypeEntities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_AttributeEntity_DataTypeEntities_DataTypeId",
                table: "AttributeEntity",
                column: "DataTypeId",
                principalTable: "DataTypeEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
