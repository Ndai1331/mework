using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class quoc_v35 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Users_Wards_WardId1",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Users_WardId1",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "WardId1",
                table: "Users");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "WardId1",
                table: "Users",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_WardId1",
                table: "Users",
                column: "WardId1",
                unique: true,
                filter: "[WardId1] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Users_Wards_WardId1",
                table: "Users",
                column: "WardId1",
                principalTable: "Wards",
                principalColumn: "Id");
        }
    }
}
