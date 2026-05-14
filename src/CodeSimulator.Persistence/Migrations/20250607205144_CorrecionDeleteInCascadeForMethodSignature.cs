using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CorrecionDeleteInCascadeForMethodSignature : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "MethodImplementationId",
                table: "MethodSignatureEntities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "MethodSignatureEntities",
                keyColumn: "Id",
                keyValue: new Guid("01000000-0000-0000-0000-000000000111"),
                column: "MethodImplementationId",
                value: new Guid("00000000-0000-0000-0000-000000000111"));

            migrationBuilder.UpdateData(
                table: "MethodSignatureEntities",
                keyColumn: "Id",
                keyValue: new Guid("01000000-0000-0000-0000-000000000112"),
                column: "MethodImplementationId",
                value: new Guid("00000000-0000-0000-0000-000000000112"));

            migrationBuilder.UpdateData(
                table: "MethodSignatureEntities",
                keyColumn: "Id",
                keyValue: new Guid("01000000-0000-0000-0000-000000000113"),
                column: "MethodImplementationId",
                value: new Guid("00000000-0000-0000-0000-000000000113"));

            migrationBuilder.UpdateData(
                table: "MethodSignatureEntities",
                keyColumn: "Id",
                keyValue: new Guid("01000000-0000-0000-0000-000000000114"),
                column: "MethodImplementationId",
                value: new Guid("00000000-0000-0000-0000-000000000114"));

            migrationBuilder.UpdateData(
                table: "MethodSignatureEntities",
                keyColumn: "Id",
                keyValue: new Guid("01000000-0000-0000-0000-000000000115"),
                column: "MethodImplementationId",
                value: new Guid("00000000-0000-0000-0000-000000000115"));

            migrationBuilder.UpdateData(
                table: "MethodSignatureEntities",
                keyColumn: "Id",
                keyValue: new Guid("01000000-0000-0000-0000-000000000116"),
                column: "MethodImplementationId",
                value: new Guid("00000000-0000-0000-0000-000000000116"));

            migrationBuilder.UpdateData(
                table: "MethodSignatureEntities",
                keyColumn: "Id",
                keyValue: new Guid("01000000-0000-0000-0000-000000000117"),
                column: "MethodImplementationId",
                value: new Guid("00000000-0000-0000-0000-000000000117"));

            migrationBuilder.UpdateData(
                table: "MethodSignatureEntities",
                keyColumn: "Id",
                keyValue: new Guid("01000000-0000-0000-0000-000000000118"),
                column: "MethodImplementationId",
                value: new Guid("00000000-0000-0000-0000-000000000118"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MethodImplementationId",
                table: "MethodSignatureEntities");
        }
    }
}
