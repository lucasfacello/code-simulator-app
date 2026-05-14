using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedPredefinedMethodsAndVoid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DataTypeEntities",
                columns: new[] { "Id", "BaseClassId", "DataTypeKind", "Inheritance", "Name" },
                values: new object[] { new Guid("030c21ec-8635-48e3-af7e-68fda450dace"), null, "Class", 0, "Type" });

            migrationBuilder.InsertData(
                table: "DataTypeEntities",
                columns: new[] { "Id", "DataTypeKind", "Name" },
                values: new object[] { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000000"), "Primitive", "void" });

            migrationBuilder.InsertData(
                table: "MethodEntities",
                columns: new[] { "Id", "Access", "ClassId", "KeyWord", "Name", "ReturnTypeId" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000111"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "Equals", new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000001") },
                    { new Guid("00000000-0000-0000-0000-000000000112"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "Equals", new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000001") },
                    { new Guid("00000000-0000-0000-0000-000000000114"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "GetHashCode", new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000008") },
                    { new Guid("00000000-0000-0000-0000-000000000116"), 2, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "MemberwiseClone", new Guid("030c21ec-8635-48e3-af7e-68fda450daca") },
                    { new Guid("00000000-0000-0000-0000-000000000117"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "ReferenceEquals", new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000001") },
                    { new Guid("00000000-0000-0000-0000-000000000118"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "ToString", new Guid("030c21ec-8635-48e3-af7e-68fda450dacb") },
                    { new Guid("00000000-0000-0000-0000-000000000113"), 2, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "Finalize", new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000000") },
                    { new Guid("00000000-0000-0000-0000-000000000115"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "GetType", new Guid("030c21ec-8635-48e3-af7e-68fda450dace") }
                });

            migrationBuilder.InsertData(
                table: "ParameterEntities",
                columns: new[] { "Id", "DataTypeId", "MethodId", "Name" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000101"), new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), new Guid("00000000-0000-0000-0000-000000000111"), "obj" },
                    { new Guid("00000000-0000-0000-0000-000000000102"), new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), new Guid("00000000-0000-0000-0000-000000000112"), "objA" },
                    { new Guid("00000000-0000-0000-0000-000000000103"), new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), new Guid("00000000-0000-0000-0000-000000000112"), "objB" },
                    { new Guid("00000000-0000-0000-0000-000000000104"), new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), new Guid("00000000-0000-0000-0000-000000000117"), "objA" },
                    { new Guid("00000000-0000-0000-0000-000000000105"), new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), new Guid("00000000-0000-0000-0000-000000000117"), "objB" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000113"));

            migrationBuilder.DeleteData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000114"));

            migrationBuilder.DeleteData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000115"));

            migrationBuilder.DeleteData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000116"));

            migrationBuilder.DeleteData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000118"));

            migrationBuilder.DeleteData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000101"));

            migrationBuilder.DeleteData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000102"));

            migrationBuilder.DeleteData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000103"));

            migrationBuilder.DeleteData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000104"));

            migrationBuilder.DeleteData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000105"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dace"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000000"));

            migrationBuilder.DeleteData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000111"));

            migrationBuilder.DeleteData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000112"));

            migrationBuilder.DeleteData(
                table: "MethodEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000117"));
        }
    }
}
