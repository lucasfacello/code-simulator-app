using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PolimorfismoEnParametros : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ParameterEntities_ClassEntities_InstantiatedTypeId",
                table: "ParameterEntities");

            migrationBuilder.AlterColumn<Guid>(
                name: "InstantiatedTypeId",
                table: "ParameterEntities",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000101"),
                column: "InstantiatedTypeId",
                value: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000102"),
                column: "InstantiatedTypeId",
                value: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000103"),
                column: "InstantiatedTypeId",
                value: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000104"),
                column: "InstantiatedTypeId",
                value: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000105"),
                column: "InstantiatedTypeId",
                value: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<Guid>(
                name: "InstantiatedTypeId",
                table: "ParameterEntities",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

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

            migrationBuilder.AddForeignKey(
                name: "FK_ParameterEntities_ClassEntities_InstantiatedTypeId",
                table: "ParameterEntities",
                column: "InstantiatedTypeId",
                principalTable: "ClassEntities",
                principalColumn: "Id");
        }
    }
}
