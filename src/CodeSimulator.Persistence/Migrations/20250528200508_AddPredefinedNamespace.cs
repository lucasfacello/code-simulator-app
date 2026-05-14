using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddPredefinedNamespace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttributeEntities_DataTypeEntities_ClassAssociatedId",
                table: "AttributeEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_DataTypeEntities_DataTypeEntities_BaseClassId",
                table: "DataTypeEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_MethodEntities_DataTypeEntities_ClassAssociatedId",
                table: "MethodEntities");

            migrationBuilder.DropIndex(
                name: "IX_DataTypeEntities_BaseClassId",
                table: "DataTypeEntities");

            migrationBuilder.DropColumn(
                name: "BaseClassId",
                table: "DataTypeEntities");

            migrationBuilder.DropColumn(
                name: "DataTypeKind",
                table: "DataTypeEntities");

            migrationBuilder.DropColumn(
                name: "Inheritance",
                table: "DataTypeEntities");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "DataTypeEntities");

            migrationBuilder.CreateTable(
                name: "ClassEntities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Inheritance = table.Column<int>(type: "int", nullable: false),
                    BaseClassId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ClassEntities_ClassEntities_BaseClassId",
                        column: x => x.BaseClassId,
                        principalTable: "ClassEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ClassEntities_DataTypeEntities_Id",
                        column: x => x.Id,
                        principalTable: "DataTypeEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PrimitiveTypeEntities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrimitiveTypeEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PrimitiveTypeEntities_DataTypeEntities_Id",
                        column: x => x.Id,
                        principalTable: "DataTypeEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "NamespaceEntities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NamespaceEntities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NamespaceMemberEntity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaseNamespaceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NamespaceMemberEntity", x => x.Id);
                    table.ForeignKey(
                        name: "FK_NamespaceMemberEntity_NamespaceEntities_BaseNamespaceId",
                        column: x => x.BaseNamespaceId,
                        principalTable: "NamespaceEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "ClassEntities",
                columns: new[] { "Id", "BaseClassId", "Inheritance" },
                values: new object[,]
                {
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), null, 0 },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dace"), null, 0 }
                });

            migrationBuilder.InsertData(
                table: "NamespaceMemberEntity",
                columns: new[] { "Id", "BaseNamespaceId", "Name" },
                values: new object[,]
                {
                    { new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), null, "System" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000000"), null, "void" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000001"), null, "bool" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000002"), null, "byte" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000003"), null, "sbyte" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000004"), null, "char" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000005"), null, "decimal" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000006"), null, "double" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000007"), null, "float" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000008"), null, "int" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000009"), null, "uint" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000a"), null, "nint" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000b"), null, "nuint" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000c"), null, "long" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000d"), null, "ulong" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000e"), null, "short" },
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000f"), null, "ushort" }
                });

            migrationBuilder.InsertData(
                table: "PrimitiveTypeEntities",
                column: "Id",
                values: new object[]
                {
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000000"),
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000001"),
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000002"),
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000003"),
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000004"),
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000005"),
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000006"),
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000007"),
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000008"),
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000009"),
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000a"),
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000b"),
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000c"),
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000d"),
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000e"),
                    new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000f")
                });

            migrationBuilder.InsertData(
                table: "ClassEntities",
                columns: new[] { "Id", "BaseClassId", "Inheritance" },
                values: new object[,]
                {
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacb"), new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0 },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacc"), new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0 },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacd"), new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0 }
                });

            migrationBuilder.InsertData(
                table: "NamespaceEntities",
                column: "Id",
                value: new Guid("030c21ec-0921-48e3-af7e-68fda450daca"));

            migrationBuilder.InsertData(
                table: "NamespaceMemberEntity",
                columns: new[] { "Id", "BaseNamespaceId", "Name" },
                values: new object[,]
                {
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), "Object" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacb"), new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), "String" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacc"), new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), "Delegate" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacd"), new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), "Dynamic" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dace"), new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), "Type" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClassEntities_BaseClassId",
                table: "ClassEntities",
                column: "BaseClassId");

            migrationBuilder.CreateIndex(
                name: "IX_NamespaceMemberEntity_BaseNamespaceId",
                table: "NamespaceMemberEntity",
                column: "BaseNamespaceId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttributeEntities_ClassEntities_ClassAssociatedId",
                table: "AttributeEntities",
                column: "ClassAssociatedId",
                principalTable: "ClassEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DataTypeEntities_NamespaceMemberEntity_Id",
                table: "DataTypeEntities",
                column: "Id",
                principalTable: "NamespaceMemberEntity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MethodEntities_ClassEntities_ClassAssociatedId",
                table: "MethodEntities",
                column: "ClassAssociatedId",
                principalTable: "ClassEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_NamespaceEntities_NamespaceMemberEntity_Id",
                table: "NamespaceEntities",
                column: "Id",
                principalTable: "NamespaceMemberEntity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttributeEntities_ClassEntities_ClassAssociatedId",
                table: "AttributeEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_DataTypeEntities_NamespaceMemberEntity_Id",
                table: "DataTypeEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_MethodEntities_ClassEntities_ClassAssociatedId",
                table: "MethodEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_NamespaceEntities_NamespaceMemberEntity_Id",
                table: "NamespaceEntities");

            migrationBuilder.DropTable(
                name: "ClassEntities");

            migrationBuilder.DropTable(
                name: "PrimitiveTypeEntities");

            migrationBuilder.DropTable(
                name: "NamespaceMemberEntity");

            migrationBuilder.DropTable(
                name: "NamespaceEntities");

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

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dace"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000000"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000001"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000002"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000003"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000004"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000005"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000006"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000007"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000008"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000009"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000a"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000b"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000c"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000d"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000e"));

            migrationBuilder.DeleteData(
                table: "DataTypeEntities",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000f"));

            migrationBuilder.AddColumn<Guid>(
                name: "BaseClassId",
                table: "DataTypeEntities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DataTypeKind",
                table: "DataTypeEntities",
                type: "nvarchar(21)",
                maxLength: 21,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "Inheritance",
                table: "DataTypeEntities",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "DataTypeEntities",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "DataTypeEntities",
                columns: new[] { "Id", "BaseClassId", "DataTypeKind", "Inheritance", "Name" },
                values: new object[,]
                {
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), null, "Class", 0, "Object" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dace"), null, "Class", 0, "Type" }
                });

            migrationBuilder.InsertData(
                table: "DataTypeEntities",
                columns: new[] { "Id", "DataTypeKind", "Name" },
                values: new object[,]
                {
                    { new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000000"), "Primitive", "void" },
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

            migrationBuilder.InsertData(
                table: "DataTypeEntities",
                columns: new[] { "Id", "BaseClassId", "DataTypeKind", "Inheritance", "Name" },
                values: new object[,]
                {
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacb"), new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), "Class", 0, "String" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacc"), new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), "Class", 0, "Delegate" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacd"), new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), "Class", 0, "Dynamic" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_DataTypeEntities_BaseClassId",
                table: "DataTypeEntities",
                column: "BaseClassId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttributeEntities_DataTypeEntities_ClassAssociatedId",
                table: "AttributeEntities",
                column: "ClassAssociatedId",
                principalTable: "DataTypeEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DataTypeEntities_DataTypeEntities_BaseClassId",
                table: "DataTypeEntities",
                column: "BaseClassId",
                principalTable: "DataTypeEntities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MethodEntities_DataTypeEntities_ClassAssociatedId",
                table: "MethodEntities",
                column: "ClassAssociatedId",
                principalTable: "DataTypeEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
