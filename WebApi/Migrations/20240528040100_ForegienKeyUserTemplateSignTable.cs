using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class ForegienKeyUserTemplateSignTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_UserTemplateSignFiles_TemplateSignFiles_TemplateSignFileId",
                table: "UserTemplateSignFiles");

            migrationBuilder.DropIndex(
                name: "IX_UserTemplateSignFiles_TemplateSignFileId",
                table: "UserTemplateSignFiles");

            migrationBuilder.DropColumn(
                name: "TemplateSignFileId",
                table: "UserTemplateSignFiles");

            migrationBuilder.DropColumn(
                name: "Order",
                table: "TemplateSignFiles");

            migrationBuilder.DropColumn(
                name: "PageNumberSign",
                table: "TemplateSignFiles");

            migrationBuilder.DropColumn(
                name: "X",
                table: "TemplateSignFiles");

            migrationBuilder.DropColumn(
                name: "Y",
                table: "TemplateSignFiles");

            migrationBuilder.AlterColumn<Guid>(
                name: "TemplateId",
                table: "UserTemplateSignFiles",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AlterColumn<Guid>(
                name: "SignUserId",
                table: "UserTemplateSignFiles",
                type: "uniqueidentifier",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier");

            migrationBuilder.AddColumn<int>(
                name: "Order",
                table: "UserTemplateSignFiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PageNumberSign",
                table: "UserTemplateSignFiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "X",
                table: "UserTemplateSignFiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Y",
                table: "UserTemplateSignFiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "TemplateSignFiles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedUserId",
                table: "TemplateSignFiles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsDeleted",
                table: "TemplateSignFiles",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateIndex(
                name: "IX_UserTemplateSignFiles_TemplateId",
                table: "UserTemplateSignFiles",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_TemplateSignFiles_CreatedUserId",
                table: "TemplateSignFiles",
                column: "CreatedUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_TemplateSignFiles_Users_CreatedUserId",
                table: "TemplateSignFiles",
                column: "CreatedUserId",
                principalTable: "Users",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_UserTemplateSignFiles_TemplateSignFiles_TemplateId",
                table: "UserTemplateSignFiles",
                column: "TemplateId",
                principalTable: "TemplateSignFiles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TemplateSignFiles_Users_CreatedUserId",
                table: "TemplateSignFiles");

            migrationBuilder.DropForeignKey(
                name: "FK_UserTemplateSignFiles_TemplateSignFiles_TemplateId",
                table: "UserTemplateSignFiles");

            migrationBuilder.DropIndex(
                name: "IX_UserTemplateSignFiles_TemplateId",
                table: "UserTemplateSignFiles");

            migrationBuilder.DropIndex(
                name: "IX_TemplateSignFiles_CreatedUserId",
                table: "TemplateSignFiles");

            migrationBuilder.DropColumn(
                name: "Order",
                table: "UserTemplateSignFiles");

            migrationBuilder.DropColumn(
                name: "PageNumberSign",
                table: "UserTemplateSignFiles");

            migrationBuilder.DropColumn(
                name: "X",
                table: "UserTemplateSignFiles");

            migrationBuilder.DropColumn(
                name: "Y",
                table: "UserTemplateSignFiles");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "TemplateSignFiles");

            migrationBuilder.DropColumn(
                name: "CreatedUserId",
                table: "TemplateSignFiles");

            migrationBuilder.DropColumn(
                name: "IsDeleted",
                table: "TemplateSignFiles");

            migrationBuilder.AlterColumn<Guid>(
                name: "TemplateId",
                table: "UserTemplateSignFiles",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AlterColumn<Guid>(
                name: "SignUserId",
                table: "UserTemplateSignFiles",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TemplateSignFileId",
                table: "UserTemplateSignFiles",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Order",
                table: "TemplateSignFiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PageNumberSign",
                table: "TemplateSignFiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "X",
                table: "TemplateSignFiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Y",
                table: "TemplateSignFiles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_UserTemplateSignFiles_TemplateSignFileId",
                table: "UserTemplateSignFiles",
                column: "TemplateSignFileId");

            migrationBuilder.AddForeignKey(
                name: "FK_UserTemplateSignFiles_TemplateSignFiles_TemplateSignFileId",
                table: "UserTemplateSignFiles",
                column: "TemplateSignFileId",
                principalTable: "TemplateSignFiles",
                principalColumn: "Id");
        }
    }
}
