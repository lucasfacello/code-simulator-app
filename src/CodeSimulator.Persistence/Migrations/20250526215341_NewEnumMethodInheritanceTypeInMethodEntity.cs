using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class NewEnumMethodInheritanceTypeInMethodEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "KeyWord",
                table: "MethodEntities",
                newName: "InheritanceType");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InheritanceType",
                table: "MethodEntities",
                newName: "KeyWord");
        }
    }
}
