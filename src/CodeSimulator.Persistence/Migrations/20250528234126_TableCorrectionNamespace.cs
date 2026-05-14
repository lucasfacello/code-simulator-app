using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TableCorrectionNamespace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AttributeEntities_DataTypeEntities_DataTypeId",
                table: "AttributeEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_ClassEntities_DataTypeEntities_Id",
                table: "ClassEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_LocalVariableEntities_DataTypeEntities_DataTypeId",
                table: "LocalVariableEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_MethodEntities_DataTypeEntities_ReturnTypeId",
                table: "MethodEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_NamespaceEntities_NamespaceMemberEntity_Id",
                table: "NamespaceEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_ParameterEntities_DataTypeEntities_DataTypeId",
                table: "ParameterEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_PrimitiveTypeEntities_DataTypeEntities_Id",
                table: "PrimitiveTypeEntities");

            migrationBuilder.DropTable(
                name: "DataTypeEntities");

            migrationBuilder.DropTable(
                name: "NamespaceMemberEntity");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PrimitiveTypeEntities",
                table: "PrimitiveTypeEntities");

            migrationBuilder.RenameTable(
                name: "PrimitiveTypeEntities",
                newName: "PrimitiveTypeEntity");

            migrationBuilder.AddColumn<Guid>(
                name: "BaseNamespaceId",
                table: "NamespaceEntities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "NamespaceEntities",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "BaseNamespaceId",
                table: "ClassEntities",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "ClassEntities",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "BaseNamespaceId",
                table: "PrimitiveTypeEntity",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "PrimitiveTypeEntity",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PrimitiveTypeEntity",
                table: "PrimitiveTypeEntity",
                column: "Id");

            migrationBuilder.UpdateData(
                table: "ClassEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450daca"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), "Object" });

            migrationBuilder.UpdateData(
                table: "ClassEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacb"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), "String" });

            migrationBuilder.UpdateData(
                table: "ClassEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacc"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), "Delegate" });

            migrationBuilder.UpdateData(
                table: "ClassEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dacd"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), "Dynamic" });

            migrationBuilder.UpdateData(
                table: "ClassEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-8635-48e3-af7e-68fda450dace"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), "Type" });

            migrationBuilder.UpdateData(
                table: "NamespaceEntities",
                keyColumn: "Id",
                keyValue: new Guid("030c21ec-0921-48e3-af7e-68fda450daca"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "System" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000000"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "void" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000001"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "bool" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000002"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "byte" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000003"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "sbyte" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000004"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "char" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000005"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "decimal" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000006"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "double" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000007"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "float" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000008"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "int" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000009"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "uint" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000a"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "nint" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000b"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "nuint" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000c"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "long" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000d"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "ulong" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000e"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "short" });

            migrationBuilder.UpdateData(
                table: "PrimitiveTypeEntity",
                keyColumn: "Id",
                keyValue: new Guid("a1a1a1a1-a1a1-4a1a-a1a1-00000000000f"),
                columns: new[] { "BaseNamespaceId", "Name" },
                values: new object[] { null, "ushort" });

            migrationBuilder.CreateIndex(
                name: "IX_NamespaceEntities_BaseNamespaceId",
                table: "NamespaceEntities",
                column: "BaseNamespaceId");

            migrationBuilder.CreateIndex(
                name: "IX_ClassEntities_BaseNamespaceId",
                table: "ClassEntities",
                column: "BaseNamespaceId");

            migrationBuilder.CreateIndex(
                name: "IX_PrimitiveTypeEntity_BaseNamespaceId",
                table: "PrimitiveTypeEntity",
                column: "BaseNamespaceId");

            migrationBuilder.AddForeignKey(
                name: "FK_ClassEntities_NamespaceEntities_BaseNamespaceId",
                table: "ClassEntities",
                column: "BaseNamespaceId",
                principalTable: "NamespaceEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NamespaceEntities_NamespaceEntities_BaseNamespaceId",
                table: "NamespaceEntities",
                column: "BaseNamespaceId",
                principalTable: "NamespaceEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PrimitiveTypeEntity_NamespaceEntities_BaseNamespaceId",
                table: "PrimitiveTypeEntity",
                column: "BaseNamespaceId",
                principalTable: "NamespaceEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ClassEntities_NamespaceEntities_BaseNamespaceId",
                table: "ClassEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_NamespaceEntities_NamespaceEntities_BaseNamespaceId",
                table: "NamespaceEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_PrimitiveTypeEntity_NamespaceEntities_BaseNamespaceId",
                table: "PrimitiveTypeEntity");

            migrationBuilder.DropIndex(
                name: "IX_NamespaceEntities_BaseNamespaceId",
                table: "NamespaceEntities");

            migrationBuilder.DropIndex(
                name: "IX_ClassEntities_BaseNamespaceId",
                table: "ClassEntities");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PrimitiveTypeEntity",
                table: "PrimitiveTypeEntity");

            migrationBuilder.DropIndex(
                name: "IX_PrimitiveTypeEntity_BaseNamespaceId",
                table: "PrimitiveTypeEntity");

            migrationBuilder.DropColumn(
                name: "BaseNamespaceId",
                table: "NamespaceEntities");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "NamespaceEntities");

            migrationBuilder.DropColumn(
                name: "BaseNamespaceId",
                table: "ClassEntities");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "ClassEntities");

            migrationBuilder.DropColumn(
                name: "BaseNamespaceId",
                table: "PrimitiveTypeEntity");

            migrationBuilder.DropColumn(
                name: "Name",
                table: "PrimitiveTypeEntity");

            migrationBuilder.RenameTable(
                name: "PrimitiveTypeEntity",
                newName: "PrimitiveTypeEntities");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PrimitiveTypeEntities",
                table: "PrimitiveTypeEntities",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "NamespaceMemberEntity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BaseNamespaceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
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

            migrationBuilder.CreateTable(
                name: "DataTypeEntities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DataTypeEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DataTypeEntities_NamespaceMemberEntity_Id",
                        column: x => x.Id,
                        principalTable: "NamespaceMemberEntity",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "NamespaceMemberEntity",
                columns: new[] { "Id", "BaseNamespaceId", "Name" },
                values: new object[,]
                {
                    { new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), null, "System" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), "Object" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacb"), new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), "String" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacc"), new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), "Delegate" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dacd"), new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), "Dynamic" },
                    { new Guid("030c21ec-8635-48e3-af7e-68fda450dace"), new Guid("030c21ec-0921-48e3-af7e-68fda450daca"), "Type" },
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
                table: "DataTypeEntities",
                column: "Id",
                values: new object[]
                {
                    new Guid("030c21ec-8635-48e3-af7e-68fda450daca"),
                    new Guid("030c21ec-8635-48e3-af7e-68fda450dacb"),
                    new Guid("030c21ec-8635-48e3-af7e-68fda450dacc"),
                    new Guid("030c21ec-8635-48e3-af7e-68fda450dacd"),
                    new Guid("030c21ec-8635-48e3-af7e-68fda450dace"),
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

            migrationBuilder.CreateIndex(
                name: "IX_NamespaceMemberEntity_BaseNamespaceId",
                table: "NamespaceMemberEntity",
                column: "BaseNamespaceId");

            migrationBuilder.AddForeignKey(
                name: "FK_AttributeEntities_DataTypeEntities_DataTypeId",
                table: "AttributeEntities",
                column: "DataTypeId",
                principalTable: "DataTypeEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ClassEntities_DataTypeEntities_Id",
                table: "ClassEntities",
                column: "Id",
                principalTable: "DataTypeEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LocalVariableEntities_DataTypeEntities_DataTypeId",
                table: "LocalVariableEntities",
                column: "DataTypeId",
                principalTable: "DataTypeEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MethodEntities_DataTypeEntities_ReturnTypeId",
                table: "MethodEntities",
                column: "ReturnTypeId",
                principalTable: "DataTypeEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_NamespaceEntities_NamespaceMemberEntity_Id",
                table: "NamespaceEntities",
                column: "Id",
                principalTable: "NamespaceMemberEntity",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ParameterEntities_DataTypeEntities_DataTypeId",
                table: "ParameterEntities",
                column: "DataTypeId",
                principalTable: "DataTypeEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PrimitiveTypeEntities_DataTypeEntities_Id",
                table: "PrimitiveTypeEntities",
                column: "Id",
                principalTable: "DataTypeEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
