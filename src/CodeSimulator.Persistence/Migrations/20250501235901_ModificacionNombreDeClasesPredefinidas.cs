using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ModificacionNombreDeClasesPredefinidas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450daca"),
                column: "Name",
                value: "Object");

            migrationBuilder.UpdateData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacb"),
                column: "Name",
                value: "String");

            migrationBuilder.UpdateData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacc"),
                column: "Name",
                value: "Delegate");

            migrationBuilder.UpdateData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacd"),
                column: "Name",
                value: "Dynamic");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450daca"),
                column: "Name",
                value: "object");

            migrationBuilder.UpdateData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacb"),
                column: "Name",
                value: "string");

            migrationBuilder.UpdateData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacc"),
                column: "Name",
                value: "delegate");

            migrationBuilder.UpdateData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacd"),
                column: "Name",
                value: "dynamic");
        }
    }
}
