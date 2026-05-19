using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class quoc_v22 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Image",
                table: "Specialties");

            migrationBuilder.AddColumn<Guid>(
                name: "ImageId",
                table: "Specialties",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Specialties",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Specialties_ImageId",
                table: "Specialties",
                column: "ImageId");

            migrationBuilder.AddForeignKey(
                name: "FK_Specialties_StaticFiles_ImageId",
                table: "Specialties",
                column: "ImageId",
                principalTable: "StaticFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Specialties_StaticFiles_ImageId",
                table: "Specialties");

            migrationBuilder.DropIndex(
                name: "IX_Specialties_ImageId",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "ImageId",
                table: "Specialties");

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Specialties");

            migrationBuilder.AddColumn<string>(
                name: "Image",
                table: "Specialties",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
