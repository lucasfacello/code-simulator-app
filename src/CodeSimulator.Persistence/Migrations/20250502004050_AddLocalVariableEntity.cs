using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddLocalVariableEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "LocalVariableEntities",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DataTypeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MethodId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LocalVariableEntities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LocalVariableEntities_DataTypeEntities_DataTypeId",
                        column: x => x.DataTypeId,
                        principalTable: "DataTypeEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_LocalVariableEntities_MethodEntities_MethodId",
                        column: x => x.MethodId,
                        principalTable: "MethodEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LocalVariableEntities_DataTypeId",
                table: "LocalVariableEntities",
                column: "DataTypeId");

            migrationBuilder.CreateIndex(
                name: "IX_LocalVariableEntities_MethodId",
                table: "LocalVariableEntities",
                column: "MethodId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LocalVariableEntities");
        }
    }
}
