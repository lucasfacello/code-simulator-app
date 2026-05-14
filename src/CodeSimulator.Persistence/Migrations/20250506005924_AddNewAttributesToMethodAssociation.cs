using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CodeSimulator.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddNewAttributesToMethodAssociation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "AttributeInvokesId",
                table: "MethodAssociations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "InvokationType",
                table: "MethodAssociations",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LocalVariableInvokesId",
                table: "MethodAssociations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ParameterInvokesId",
                table: "MethodAssociations",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_MethodAssociations_AttributeInvokesId",
                table: "MethodAssociations",
                column: "AttributeInvokesId");

            migrationBuilder.CreateIndex(
                name: "IX_MethodAssociations_LocalVariableInvokesId",
                table: "MethodAssociations",
                column: "LocalVariableInvokesId");

            migrationBuilder.CreateIndex(
                name: "IX_MethodAssociations_ParameterInvokesId",
                table: "MethodAssociations",
                column: "ParameterInvokesId");

            migrationBuilder.AddForeignKey(
                name: "FK_MethodAssociations_AttributeEntities_AttributeInvokesId",
                table: "MethodAssociations",
                column: "AttributeInvokesId",
                principalTable: "AttributeEntities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MethodAssociations_LocalVariableEntities_LocalVariableInvokesId",
                table: "MethodAssociations",
                column: "LocalVariableInvokesId",
                principalTable: "LocalVariableEntities",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_MethodAssociations_ParameterEntities_ParameterInvokesId",
                table: "MethodAssociations",
                column: "ParameterInvokesId",
                principalTable: "ParameterEntities",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_MethodAssociations_AttributeEntities_AttributeInvokesId",
                table: "MethodAssociations");

            migrationBuilder.DropForeignKey(
                name: "FK_MethodAssociations_LocalVariableEntities_LocalVariableInvokesId",
                table: "MethodAssociations");

            migrationBuilder.DropForeignKey(
                name: "FK_MethodAssociations_ParameterEntities_ParameterInvokesId",
                table: "MethodAssociations");

            migrationBuilder.DropIndex(
                name: "IX_MethodAssociations_AttributeInvokesId",
                table: "MethodAssociations");

            migrationBuilder.DropIndex(
                name: "IX_MethodAssociations_LocalVariableInvokesId",
                table: "MethodAssociations");

            migrationBuilder.DropIndex(
                name: "IX_MethodAssociations_ParameterInvokesId",
                table: "MethodAssociations");

            migrationBuilder.DropColumn(
                name: "AttributeInvokesId",
                table: "MethodAssociations");

            migrationBuilder.DropColumn(
                name: "InvokationType",
                table: "MethodAssociations");

            migrationBuilder.DropColumn(
                name: "LocalVariableInvokesId",
                table: "MethodAssociations");

            migrationBuilder.DropColumn(
                name: "ParameterInvokesId",
                table: "MethodAssociations");
        }
    }
}
