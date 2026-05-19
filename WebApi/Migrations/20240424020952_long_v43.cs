using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class long_v43 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SigningFiles_DocumentFiles_DocumentFileId",
                table: "SigningFiles");

            migrationBuilder.DropIndex(
                name: "IX_SigningFiles_DocumentFileId",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "DocumentFileId",
                table: "SigningFiles");

            migrationBuilder.AddColumn<Guid>(
                name: "File1Id",
                table: "SigningFiles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "File2Id",
                table: "SigningFiles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsReceiver1Sign",
                table: "SigningFiles",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsReceiver2Sign",
                table: "SigningFiles",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PageNumberSign1",
                table: "SigningFiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PageNumberSign2",
                table: "SigningFiles",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SigningFiles_File1Id",
                table: "SigningFiles",
                column: "File1Id");

            migrationBuilder.CreateIndex(
                name: "IX_SigningFiles_File2Id",
                table: "SigningFiles",
                column: "File2Id");

            migrationBuilder.CreateIndex(
                name: "IX_SigningFiles_FileId",
                table: "SigningFiles",
                column: "FileId");

            migrationBuilder.AddForeignKey(
                name: "FK_SigningFiles_DocumentFiles_File1Id",
                table: "SigningFiles",
                column: "File1Id",
                principalTable: "DocumentFiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SigningFiles_DocumentFiles_File2Id",
                table: "SigningFiles",
                column: "File2Id",
                principalTable: "DocumentFiles",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SigningFiles_DocumentFiles_FileId",
                table: "SigningFiles",
                column: "FileId",
                principalTable: "DocumentFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SigningFiles_DocumentFiles_File1Id",
                table: "SigningFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_SigningFiles_DocumentFiles_File2Id",
                table: "SigningFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_SigningFiles_DocumentFiles_FileId",
                table: "SigningFiles");

            migrationBuilder.DropIndex(
                name: "IX_SigningFiles_File1Id",
                table: "SigningFiles");

            migrationBuilder.DropIndex(
                name: "IX_SigningFiles_File2Id",
                table: "SigningFiles");

            migrationBuilder.DropIndex(
                name: "IX_SigningFiles_FileId",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "File1Id",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "File2Id",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "IsReceiver1Sign",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "IsReceiver2Sign",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "PageNumberSign1",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "PageNumberSign2",
                table: "SigningFiles");

            migrationBuilder.AddColumn<Guid>(
                name: "DocumentFileId",
                table: "SigningFiles",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_SigningFiles_DocumentFileId",
                table: "SigningFiles",
                column: "DocumentFileId");

            migrationBuilder.AddForeignKey(
                name: "FK_SigningFiles_DocumentFiles_DocumentFileId",
                table: "SigningFiles",
                column: "DocumentFileId",
                principalTable: "DocumentFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
