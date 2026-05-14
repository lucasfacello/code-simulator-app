using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EnumMemberScopeInMethodAndAttribute : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Scope",
                table: "MethodEntities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Scope",
                table: "AttributeEntities",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.UpdateData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000111"),
                column: "Scope",
                value: 0);

            migrationBuilder.UpdateData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000112"),
                column: "Scope",
                value: 0);

            migrationBuilder.UpdateData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000113"),
                column: "Scope",
                value: 0);

            migrationBuilder.UpdateData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000114"),
                column: "Scope",
                value: 0);

            migrationBuilder.UpdateData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000115"),
                column: "Scope",
                value: 0);

            migrationBuilder.UpdateData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000116"),
                column: "Scope",
                value: 0);

            migrationBuilder.UpdateData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000117"),
                column: "Scope",
                value: 0);

            migrationBuilder.UpdateData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000118"),
                column: "Scope",
                value: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Scope",
                table: "MethodEntities");

            migrationBuilder.DropColumn(
                name: "Scope",
                table: "AttributeEntities");
        }
    }
}
