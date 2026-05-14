using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMethodAssociationEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MethodAssociations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ParentMethodId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ChildMethodId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MethodAssociations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MethodAssociations_MethodEntities_ChildMethodId",
                        column: x => x.ChildMethodId,
                        principalTable: "MethodEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_MethodAssociations_MethodEntities_ParentMethodId",
                        column: x => x.ParentMethodId,
                        principalTable: "MethodEntities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MethodAssociations_ChildMethodId",
                table: "MethodAssociations",
                column: "ChildMethodId");

            migrationBuilder.CreateIndex(
                name: "IX_MethodAssociations_ParentMethodId",
                table: "MethodAssociations",
                column: "ParentMethodId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MethodAssociations");
        }
    }
}
