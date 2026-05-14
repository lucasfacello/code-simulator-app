using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class NewInterfaceEntityAndMethodSignatureEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LocalVariableEntities_MethodEntities_MethodId",
                table: "LocalVariableEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_MethodAssociations_MethodEntities_ChildMethodId",
                table: "MethodAssociations");

            migrationBuilder.DropForeignKey(
                name: "FK_MethodAssociations_MethodEntities_ParentMethodId",
                table: "MethodAssociations");

            migrationBuilder.DropForeignKey(
                name: "FK_ParameterEntities_MethodEntities_MethodAssociatedId",
                table: "ParameterEntities");

            migrationBuilder.DropTable(
                name: "MethodEntities");

            migrationBuilder.RenameColumn(
                name: "MethodAssociatedId",
                table: "ParameterEntities",
                newName: "MethodSignatureAssociatedId");

            migrationBuilder.RenameIndex(
                name: "IX_ParameterEntities_MethodAssociatedId",
                table: "ParameterEntities",
                newName: "IX_ParameterEntities_MethodSignatureAssociatedId");

            migrationBuilder.RenameColumn(
                name: "ParentMethodId",
                table: "MethodAssociations",
                newName: "ParentMethodImplementationId");

            migrationBuilder.RenameColumn(
                name: "ChildMethodId",
                table: "MethodAssociations",
                newName: "ChildMethodImplementationId");

            migrationBuilder.RenameIndex(
                name: "IX_MethodAssociations_ParentMethodId",
                table: "MethodAssociations",
                newName: "IX_MethodAssociations_ParentMethodImplementationId");

            migrationBuilder.RenameIndex(
                name: "IX_MethodAssociations_ChildMethodId",
                table: "MethodAssociations",
                newName: "IX_MethodAssociations_ChildMethodImplementationId");

            migrationBuilder.RenameColumn(
                name: "MethodId",
                table: "LocalVariableEntities",
                newName: "MethodImplementationId");

            migrationBuilder.RenameIndex(
                name: "IX_LocalVariableEntities_MethodId",
                table: "LocalVariableEntities",
                newName: "IX_LocalVariableEntities_MethodImplementationId");

            migrationBuilder.CreateTable(
                name: "InterfaceEntities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BaseNamespaceId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InterfaceEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InterfaceEntities_NamespaceEntities_BaseNamespaceId",
                        column: x => x.BaseNamespaceId,
                        principalTable: "NamespaceEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "MethodSignatureEntities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReturnTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InterfaceAssociatedId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MethodSignatureEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MethodSignatureEntities_InterfaceEntities_InterfaceAssociatedId",
                        column: x => x.InterfaceAssociatedId,
                        principalTable: "InterfaceEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MethodImplementationEntities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MethodSignatureId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClassAssociatedId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InheritanceType = table.Column<int>(type: "int", nullable: false),
                    Access = table.Column<int>(type: "int", nullable: false),
                    Scope = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MethodImplementationEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MethodImplementationEntities_ClassEntities_ClassAssociatedId",
                        column: x => x.ClassAssociatedId,
                        principalTable: "ClassEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MethodImplementationEntities_MethodSignatureEntities_MethodSignatureId",
                        column: x => x.MethodSignatureId,
                        principalTable: "MethodSignatureEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "MethodSignatureEntities",
                columns: new[] { "Id", "InterfaceAssociatedId", "Name", "ReturnTypeId" },
                values: new object[,]
                {
                    { new Guid("01000000-0000-0000-0000-000000000111"), null, "Equals", new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000001") },
                    { new Guid("01000000-0000-0000-0000-000000000112"), null, "Equals", new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000001") },
                    { new Guid("01000000-0000-0000-0000-000000000113"), null, "Finalize", new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000000") },
                    { new Guid("01000000-0000-0000-0000-000000000114"), null, "GetHashCode", new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000008") },
                    { new Guid("01000000-0000-0000-0000-000000000115"), null, "GetType", new Guid("030c21ec-8635-48e3-af7e-68fda450dace") },
                    { new Guid("01000000-0000-0000-0000-000000000116"), null, "MemberwiseClone", new Guid("030c21ec-8635-48e3-af7e-68fda450daca") },
                    { new Guid("01000000-0000-0000-0000-000000000117"), null, "ReferenceEquals", new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000001") },
                    { new Guid("01000000-0000-0000-0000-000000000118"), null, "ToString", new Guid("030c21ec-8635-48e3-af7e-68fda450dacb") }
                });

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000101"),
                column: "MethodSignatureAssociatedId",
                value: new Guid("01000000-0000-0000-0000-000000000111"));

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000102"),
                column: "MethodSignatureAssociatedId",
                value: new Guid("01000000-0000-0000-0000-000000000112"));

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000103"),
                column: "MethodSignatureAssociatedId",
                value: new Guid("01000000-0000-0000-0000-000000000112"));

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000104"),
                column: "MethodSignatureAssociatedId",
                value: new Guid("01000000-0000-0000-0000-000000000117"));

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000105"),
                column: "MethodSignatureAssociatedId",
                value: new Guid("01000000-0000-0000-0000-000000000117"));

            migrationBuilder.InsertData(
                table: "MethodImplementationEntities",
                columns: new[] { "Id", "Access", "ClassAssociatedId", "InheritanceType", "MethodSignatureId", "Scope" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000111"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, new Guid("01000000-0000-0000-0000-000000000111"), 0 },
                    { new Guid("00000000-0000-0000-0000-000000000112"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, new Guid("01000000-0000-0000-0000-000000000112"), 0 },
                    { new Guid("00000000-0000-0000-0000-000000000113"), 2, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, new Guid("01000000-0000-0000-0000-000000000113"), 0 },
                    { new Guid("00000000-0000-0000-0000-000000000114"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, new Guid("01000000-0000-0000-0000-000000000114"), 0 },
                    { new Guid("00000000-0000-0000-0000-000000000115"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, new Guid("01000000-0000-0000-0000-000000000115"), 0 },
                    { new Guid("00000000-0000-0000-0000-000000000116"), 2, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, new Guid("01000000-0000-0000-0000-000000000116"), 0 },
                    { new Guid("00000000-0000-0000-0000-000000000117"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, new Guid("01000000-0000-0000-0000-000000000117"), 0 },
                    { new Guid("00000000-0000-0000-0000-000000000118"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, new Guid("01000000-0000-0000-0000-000000000118"), 0 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_InterfaceEntities_BaseNamespaceId",
                table: "InterfaceEntities",
                column: "BaseNamespaceId");

            migrationBuilder.CreateIndex(
                name: "IX_MethodImplementationEntities_ClassAssociatedId",
                table: "MethodImplementationEntities",
                column: "ClassAssociatedId");

            migrationBuilder.CreateIndex(
                name: "IX_MethodImplementationEntities_MethodSignatureId",
                table: "MethodImplementationEntities",
                column: "MethodSignatureId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MethodSignatureEntities_InterfaceAssociatedId",
                table: "MethodSignatureEntities",
                column: "InterfaceAssociatedId");

            migrationBuilder.CreateIndex(
                name: "IX_MethodSignatureEntities_ReturnTypeId",
                table: "MethodSignatureEntities",
                column: "ReturnTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_LocalVariableEntities_MethodImplementationEntities_MethodImplementationId",
                table: "LocalVariableEntities",
                column: "MethodImplementationId",
                principalTable: "MethodImplementationEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MethodAssociations_MethodImplementationEntities_ChildMethodImplementationId",
                table: "MethodAssociations",
                column: "ChildMethodImplementationId",
                principalTable: "MethodImplementationEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MethodAssociations_MethodImplementationEntities_ParentMethodImplementationId",
                table: "MethodAssociations",
                column: "ParentMethodImplementationId",
                principalTable: "MethodImplementationEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ParameterEntities_MethodSignatureEntities_MethodSignatureAssociatedId",
                table: "ParameterEntities",
                column: "MethodSignatureAssociatedId",
                principalTable: "MethodSignatureEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_LocalVariableEntities_MethodImplementationEntities_MethodImplementationId",
                table: "LocalVariableEntities");

            migrationBuilder.DropForeignKey(
                name: "FK_MethodAssociations_MethodImplementationEntities_ChildMethodImplementationId",
                table: "MethodAssociations");

            migrationBuilder.DropForeignKey(
                name: "FK_MethodAssociations_MethodImplementationEntities_ParentMethodImplementationId",
                table: "MethodAssociations");

            migrationBuilder.DropForeignKey(
                name: "FK_ParameterEntities_MethodSignatureEntities_MethodSignatureAssociatedId",
                table: "ParameterEntities");

            migrationBuilder.DropTable(
                name: "MethodImplementationEntities");

            migrationBuilder.DropTable(
                name: "MethodSignatureEntities");

            migrationBuilder.DropTable(
                name: "InterfaceEntities");

            migrationBuilder.RenameColumn(
                name: "MethodSignatureAssociatedId",
                table: "ParameterEntities",
                newName: "MethodAssociatedId");

            migrationBuilder.RenameIndex(
                name: "IX_ParameterEntities_MethodSignatureAssociatedId",
                table: "ParameterEntities",
                newName: "IX_ParameterEntities_MethodAssociatedId");

            migrationBuilder.RenameColumn(
                name: "ParentMethodImplementationId",
                table: "MethodAssociations",
                newName: "ParentMethodId");

            migrationBuilder.RenameColumn(
                name: "ChildMethodImplementationId",
                table: "MethodAssociations",
                newName: "ChildMethodId");

            migrationBuilder.RenameIndex(
                name: "IX_MethodAssociations_ParentMethodImplementationId",
                table: "MethodAssociations",
                newName: "IX_MethodAssociations_ParentMethodId");

            migrationBuilder.RenameIndex(
                name: "IX_MethodAssociations_ChildMethodImplementationId",
                table: "MethodAssociations",
                newName: "IX_MethodAssociations_ChildMethodId");

            migrationBuilder.RenameColumn(
                name: "MethodImplementationId",
                table: "LocalVariableEntities",
                newName: "MethodId");

            migrationBuilder.RenameIndex(
                name: "IX_LocalVariableEntities_MethodImplementationId",
                table: "LocalVariableEntities",
                newName: "IX_LocalVariableEntities_MethodId");

            migrationBuilder.CreateTable(
                name: "MethodEntities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClassAssociatedId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ReturnTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Access = table.Column<int>(type: "int", nullable: false),
                    InheritanceType = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Scope = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MethodEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MethodEntities_ClassEntities_ClassAssociatedId",
                        column: x => x.ClassAssociatedId,
                        principalTable: "ClassEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "MethodEntities",
                columns: new[] { "Id", "Access", "ClassAssociatedId", "InheritanceType", "Name", "ReturnTypeId", "Scope" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000111"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "Equals", new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000001"), 0 },
                    { new Guid("00000000-0000-0000-0000-000000000112"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "Equals", new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000001"), 0 },
                    { new Guid("00000000-0000-0000-0000-000000000113"), 2, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "Finalize", new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000000"), 0 },
                    { new Guid("00000000-0000-0000-0000-000000000114"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "GetHashCode", new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000008"), 0 },
                    { new Guid("00000000-0000-0000-0000-000000000115"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "GetType", new Guid("030c21ec-8635-48e3-af7e-68fda450dace"), 0 },
                    { new Guid("00000000-0000-0000-0000-000000000116"), 2, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "MemberwiseClone", new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0 },
                    { new Guid("00000000-0000-0000-0000-000000000117"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "ReferenceEquals", new Guid("a1a1a1a1-a1a1-4a1a-a1a1-000000000001"), 0 },
                    { new Guid("00000000-0000-0000-0000-000000000118"), 0, new Guid("030c21ec-8635-48e3-af7e-68fda450daca"), 0, "ToString", new Guid("030c21ec-8635-48e3-af7e-68fda450dacb"), 0 }
                });

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000101"),
                column: "MethodAssociatedId",
                value: new Guid("00000000-0000-0000-0000-000000000111"));

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000102"),
                column: "MethodAssociatedId",
                value: new Guid("00000000-0000-0000-0000-000000000112"));

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000103"),
                column: "MethodAssociatedId",
                value: new Guid("00000000-0000-0000-0000-000000000112"));

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000104"),
                column: "MethodAssociatedId",
                value: new Guid("00000000-0000-0000-0000-000000000117"));

            migrationBuilder.UpdateData(
                table: "ParameterEntities",
                keyColumn: "Id",
                keyValue: new Guid("00000000-0000-0000-0000-000000000105"),
                column: "MethodAssociatedId",
                value: new Guid("00000000-0000-0000-0000-000000000117"));

            migrationBuilder.CreateIndex(
                name: "IX_MethodEntities_ClassAssociatedId",
                table: "MethodEntities",
                column: "ClassAssociatedId");

            migrationBuilder.CreateIndex(
                name: "IX_MethodEntities_ReturnTypeId",
                table: "MethodEntities",
                column: "ReturnTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_LocalVariableEntities_MethodEntities_MethodId",
                table: "LocalVariableEntities",
                column: "MethodId",
                principalTable: "MethodEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_MethodAssociations_MethodEntities_ChildMethodId",
                table: "MethodAssociations",
                column: "ChildMethodId",
                principalTable: "MethodEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MethodAssociations_MethodEntities_ParentMethodId",
                table: "MethodAssociations",
                column: "ParentMethodId",
                principalTable: "MethodEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ParameterEntities_MethodEntities_MethodAssociatedId",
                table: "ParameterEntities",
                column: "MethodAssociatedId",
                principalTable: "MethodEntities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
