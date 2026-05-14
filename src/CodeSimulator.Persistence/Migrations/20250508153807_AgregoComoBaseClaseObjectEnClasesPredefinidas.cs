using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AgregoComoBaseClaseObjectEnClasesPredefinidas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacb"),
                column: "BaseClassId",
                value: new Guid("030c21ec-8635-48e3-af7e-68fda450daca"));

            migrationBuilder.UpdateData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacc"),
                column: "BaseClassId",
                value: new Guid("030c21ec-8635-48e3-af7e-68fda450daca"));

            migrationBuilder.UpdateData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacd"),
                column: "BaseClassId",
                value: new Guid("030c21ec-8635-48e3-af7e-68fda450daca"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacb"),
                column: "BaseClassId",
                value: null);

            migrationBuilder.UpdateData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacc"),
                column: "BaseClassId",
                value: null);

            migrationBuilder.UpdateData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacd"),
                column: "BaseClassId",
                value: null);
        }
    }
}
