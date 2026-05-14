using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ClassEntityHasInheritedInterfaces : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClassEntityInterfaceEntity",
                columns: table => new
                {
                    ClassEntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    InheritedInterfacesId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassEntityInterfaceEntity", x => new { x.ClassEntityId, x.InheritedInterfacesId });
                    table.ForeignKey(
                        name: "FK_ClassEntityInterfaceEntity_ClassEntities_ClassEntityId",
                        column: x => x.ClassEntityId,
                        principalTable: "ClassEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ClassEntityInterfaceEntity_InterfaceEntities_InheritedInterfacesId",
                        column: x => x.InheritedInterfacesId,
                        principalTable: "InterfaceEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ClassEntityInterfaceEntity_InheritedInterfacesId",
                table: "ClassEntityInterfaceEntity",
                column: "InheritedInterfacesId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClassEntityInterfaceEntity");
        }
    }
}
