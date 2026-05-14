using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PolimorfismInAttributeAndLocalVariable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "InstantiatedTypeId",
                table: "ParameterEntities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InstantiatedTypeId",
                table: "LocalVariableEntities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InstantiatedTypeId",
                table: "AttributeEntities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000101"),
                column: "InstantiatedTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000102"),
                column: "InstantiatedTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000103"),
                column: "InstantiatedTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000104"),
                column: "InstantiatedTypeId",
                value: null);

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000105"),
                column: "InstantiatedTypeId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_ParameterEntities_InstantiatedTypeId",
                table: "ParameterEntities",
                column: "InstantiatedTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_LocalVariableEntities_InstantiatedTypeId",
                table: "LocalVariableEntities",
                column: "InstantiatedTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_AttributeEntities_InstantiatedTypeId",
                table: "AttributeEntities",
                column: "InstantiatedTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_ParameterEntities_ClassEntities_InstantiatedTypeId",
                table: "ParameterEntities",
                column: "InstantiatedTypeId",
                principalTable: "ClassEntities",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ParameterEntities_ClassEntities_InstantiatedTypeId",
                table: "ParameterEntities");

            migrationBuilder.DropIndex(
                name: "IX_ParameterEntities_InstantiatedTypeId",
                table: "ParameterEntities");

            migrationBuilder.DropIndex(
                name: "IX_LocalVariableEntities_InstantiatedTypeId",
                table: "LocalVariableEntities");

            migrationBuilder.DropIndex(
                name: "IX_AttributeEntities_InstantiatedTypeId",
                table: "AttributeEntities");

            migrationBuilder.DropColumn(
                name: "InstantiatedTypeId",
                table: "ParameterEntities");

            migrationBuilder.DropColumn(
                name: "InstantiatedTypeId",
                table: "LocalVariableEntities");

            migrationBuilder.DropColumn(
                name: "InstantiatedTypeId",
                table: "AttributeEntities");
        }
    }
}
