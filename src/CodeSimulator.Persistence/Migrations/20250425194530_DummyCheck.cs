using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DummyCheck : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450daca"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacb"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacc"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacd"));

            migrationBuilder.InsertData(
                table: "DataTypeEntities",
                columns: new[] { "Id", "BaseClassId", "DataTypeKind", "Inheritance", "Name" },
                values: new object[,]
                {
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), null, "Class", 0, "object" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacb"), null, "Class", 0, "string" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacc"), null, "Class", 0, "delegate" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacd"), null, "Class", 0, "dynamic" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450daca"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacb"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacc"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacd"));

            migrationBuilder.InsertData(
                table: "DataTypeEntities",
                columns: new[] { "Id", "BaseClassId", "DataTypeKind", "Inheritance", "Name" },
                values: new object[,]
                {
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), null, "ClassEntity", 0, "object" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacb"), null, "ClassEntity", 0, "string" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacc"), null, "ClassEntity", 0, "delegate" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacd"), null, "ClassEntity", 0, "dynamic" }
                });
        }
    }
}
