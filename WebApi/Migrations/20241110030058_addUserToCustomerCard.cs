using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class addUserToCustomerCard : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "CustomerCards",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_CustomerCards_UserId",
                table: "CustomerCards",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerCards_Users_UserId",
                table: "CustomerCards",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerCards_Users_UserId",
                table: "CustomerCards");

            migrationBuilder.DropIndex(
                name: "IX_CustomerCards_UserId",
                table: "CustomerCards");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "CustomerCards");
        }
    }
}
