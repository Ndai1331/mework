using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class long_v21 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Image",
                table: "ServiceTypes",
                newName: "ImageUrl");

            migrationBuilder.AddColumn<Guid>(
                name: "ImageId",
                table: "ServiceTypes",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ServiceTypes_ImageId",
                table: "ServiceTypes",
                column: "ImageId");

            migrationBuilder.AddForeignKey(
                name: "FK_ServiceTypes_StaticFiles_ImageId",
                table: "ServiceTypes",
                column: "ImageId",
                principalTable: "StaticFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ServiceTypes_StaticFiles_ImageId",
                table: "ServiceTypes");

            migrationBuilder.DropIndex(
                name: "IX_ServiceTypes_ImageId",
                table: "ServiceTypes");

            migrationBuilder.DropColumn(
                name: "ImageId",
                table: "ServiceTypes");

            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "ServiceTypes",
                newName: "Image");
        }
    }
}
