using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class long_v50 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SigningFiles_DocumentFiles_FileId",
                table: "SigningFiles");

            migrationBuilder.AddColumn<DateTime>(
                name: "SignedDate",
                table: "SigningFiles",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_SigningFiles_DocumentFiles_FileId",
                table: "SigningFiles",
                column: "FileId",
                principalTable: "DocumentFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SigningFiles_DocumentFiles_FileId",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "SignedDate",
                table: "SigningFiles");

            migrationBuilder.AddForeignKey(
                name: "FK_SigningFiles_DocumentFiles_FileId",
                table: "SigningFiles",
                column: "FileId",
                principalTable: "DocumentFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
