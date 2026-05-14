using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PredefinedDataTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DataTypeEntities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataTypeKind = table.Column<string>(type: "nvarchar(21)", maxLength: 21, nullable: false),
                    Inheritance = table.Column<int>(type: "int", nullable: true),
                    BaseClassId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataTypeEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataTypeEntities_DataTypeEntities_BaseClassId",
                        column: x => x.BaseClassId,
                        principalTable: "DataTypeEntities",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "AttributeEntity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Access = table.Column<int>(type: "int", nullable: false),
                    ClassEntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AttributeEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AttributeEntity_DataTypeEntities_ClassEntityId",
                        column: x => x.ClassEntityId,
                        principalTable: "DataTypeEntities",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_AttributeEntity_DataTypeEntities_DataTypeId",
                        column: x => x.DataTypeId,
                        principalTable: "DataTypeEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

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

            migrationBuilder.InsertData(
                table: "DataTypeEntities",
                columns: new[] { "Id", "DataTypeKind", "Name" },
                values: new object[,]
                {
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000001"), "Primitive", "bool" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000002"), "Primitive", "byte" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000003"), "Primitive", "sbyte" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000004"), "Primitive", "char" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000005"), "Primitive", "decimal" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000006"), "Primitive", "double" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000007"), "Primitive", "float" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000008"), "Primitive", "int" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000009"), "Primitive", "uint" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000a"), "Primitive", "nint" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000b"), "Primitive", "nuint" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000c"), "Primitive", "long" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000d"), "Primitive", "ulong" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000e"), "Primitive", "short" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000f"), "Primitive", "ushort" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AttributeEntity_ClassEntityId",
                table: "AttributeEntity",
                column: "ClassEntityId");

            migrationBuilder.CreateIndex(
                name: "IX_AttributeEntity_DataTypeId",
                table: "AttributeEntity",
                column: "DataTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_DataTypeEntities_BaseClassId",
                table: "DataTypeEntities",
                column: "BaseClassId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AttributeEntity");

            migrationBuilder.DropTable(
                name: "DataTypeEntities");
        }
    }
}
