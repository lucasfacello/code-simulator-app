using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CreateMethodEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MethodEntities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ReturnTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ClassId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InheritanceType = table.Column<int>(type: "int", nullable: false),
                    Access = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MethodEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MethodEntities_DataTypeEntities_ClassId",
                        column: x => x.ClassId,
                        principalTable: "DataTypeEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_MethodEntities_DataTypeEntities_ReturnTypeId",
                        column: x => x.ReturnTypeId,
                        principalTable: "DataTypeEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MethodEntities_ClassId",
                table: "MethodEntities",
                column: "ClassId");

            migrationBuilder.CreateIndex(
                name: "IX_MethodEntities_ReturnTypeId",
                table: "MethodEntities",
                column: "ReturnTypeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MethodEntities");
        }
    }
}
