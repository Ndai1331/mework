using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class addFKTheKhachHang : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CardTypes_Users_CreatedUserId",
                table: "CardTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_CardTypes_Users_ModifiedUserId",
                table: "CardTypes");

            migrationBuilder.DropIndex(
                name: "IX_CardTypes_CreatedUserId",
                table: "CardTypes");

            migrationBuilder.DropIndex(
                name: "IX_CardTypes_ModifiedUserId",
                table: "CardTypes");

            migrationBuilder.DropColumn(
                name: "CreatedUserId",
                table: "CardTypes");

            migrationBuilder.DropColumn(
                name: "ModifiedUserId",
                table: "CardTypes");

            migrationBuilder.CreateIndex(
                name: "IX_CardTypes_CreatedBy",
                table: "CardTypes",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_CardTypes_ModifiedBy",
                table: "CardTypes",
                column: "ModifiedBy");

            migrationBuilder.AddForeignKey(
                name: "FK_CardTypes_Users_CreatedBy",
                table: "CardTypes",
                column: "CreatedBy",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CardTypes_Users_ModifiedBy",
                table: "CardTypes",
                column: "ModifiedBy",
                principalTable: "Users",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CardTypes_Users_CreatedBy",
                table: "CardTypes");

            migrationBuilder.DropForeignKey(
                name: "FK_CardTypes_Users_ModifiedBy",
                table: "CardTypes");

            migrationBuilder.DropIndex(
                name: "IX_CardTypes_CreatedBy",
                table: "CardTypes");

            migrationBuilder.DropIndex(
                name: "IX_CardTypes_ModifiedBy",
                table: "CardTypes");

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedUserId",
                table: "CardTypes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ModifiedUserId",
                table: "CardTypes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CardTypes_CreatedUserId",
                table: "CardTypes",
                column: "CreatedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_CardTypes_ModifiedUserId",
                table: "CardTypes",
                column: "ModifiedUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CardTypes_Users_CreatedUserId",
                table: "CardTypes",
                column: "CreatedUserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CardTypes_Users_ModifiedUserId",
                table: "CardTypes",
                column: "ModifiedUserId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
