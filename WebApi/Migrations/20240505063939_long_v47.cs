using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class long_v47 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SigningFiles_DocumentFiles_File1Id",
                table: "SigningFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_SigningFiles_DocumentFiles_File2Id",
                table: "SigningFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_SigningFiles_Users_Receiver1Id",
                table: "SigningFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_SigningFiles_Users_Receiver2Id",
                table: "SigningFiles");

            migrationBuilder.DropIndex(
                name: "IX_SigningFiles_File1Id",
                table: "SigningFiles");

            migrationBuilder.DropIndex(
                name: "IX_SigningFiles_File2Id",
                table: "SigningFiles");

            migrationBuilder.DropIndex(
                name: "IX_SigningFiles_Receiver1Id",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "File1Id",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "File1Url",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "File2Id",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "IsReceiver1Sign",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "PageNumberSign1",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "PageNumberSign2",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "Receiver1Id",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "X1",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "X2",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "Y1",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "Y2",
                table: "SigningFiles");

            migrationBuilder.RenameColumn(
                name: "Receiver2Id",
                table: "SigningFiles",
                newName: "ReceiverId");

            migrationBuilder.RenameColumn(
                name: "IsReceiver2Sign",
                table: "SigningFiles",
                newName: "IsReceiverSign");

            migrationBuilder.RenameColumn(
                name: "File2Url",
                table: "SigningFiles",
                newName: "FileUrl");

            migrationBuilder.RenameIndex(
                name: "IX_SigningFiles_Receiver2Id",
                table: "SigningFiles",
                newName: "IX_SigningFiles_ReceiverId");

            migrationBuilder.AddColumn<int>(
                name: "PageNumberSign",
                table: "SigningFiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "X",
                table: "SigningFiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Y",
                table: "SigningFiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_SigningFiles_Users_ReceiverId",
                table: "SigningFiles",
                column: "ReceiverId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SigningFiles_Users_ReceiverId",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "PageNumberSign",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "X",
                table: "SigningFiles");

            migrationBuilder.DropColumn(
                name: "Y",
                table: "SigningFiles");

            migrationBuilder.RenameColumn(
                name: "ReceiverId",
                table: "SigningFiles",
                newName: "Receiver2Id");

            migrationBuilder.RenameColumn(
                name: "IsReceiverSign",
                table: "SigningFiles",
                newName: "IsReceiver2Sign");

            migrationBuilder.RenameColumn(
                name: "FileUrl",
                table: "SigningFiles",
                newName: "File2Url");

            migrationBuilder.RenameIndex(
                name: "IX_SigningFiles_ReceiverId",
                table: "SigningFiles",
                newName: "IX_SigningFiles_Receiver2Id");

            migrationBuilder.AddColumn<Guid>(
                name: "File1Id",
                table: "SigningFiles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "File1Url",
                table: "SigningFiles",
                type: "nvarchar(max)",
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

            migrationBuilder.AddColumn<Guid>(
                name: "Receiver1Id",
                table: "SigningFiles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "X1",
                table: "SigningFiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "X2",
                table: "SigningFiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Y1",
                table: "SigningFiles",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Y2",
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
                name: "IX_SigningFiles_Receiver1Id",
                table: "SigningFiles",
                column: "Receiver1Id");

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
                name: "FK_SigningFiles_Users_Receiver1Id",
                table: "SigningFiles",
                column: "Receiver1Id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SigningFiles_Users_Receiver2Id",
                table: "SigningFiles",
                column: "Receiver2Id",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
