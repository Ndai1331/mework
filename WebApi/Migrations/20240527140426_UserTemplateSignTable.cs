using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class UserTemplateSignTable : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_TemplateSignFiles_Users_SignUserId",
                table: "TemplateSignFiles");

            migrationBuilder.DropIndex(
                name: "IX_TemplateSignFiles_SignUserId",
                table: "TemplateSignFiles");

            migrationBuilder.DropColumn(
                name: "SignUserId",
                table: "TemplateSignFiles");

            migrationBuilder.CreateTable(
                name: "UserTemplateSignFiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TemplateId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SignUserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TemplateSignFileId = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTemplateSignFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserTemplateSignFiles_TemplateSignFiles_TemplateSignFileId",
                        column: x => x.TemplateSignFileId,
                        principalTable: "TemplateSignFiles",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserTemplateSignFiles_Users_SignUserId",
                        column: x => x.SignUserId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_UserTemplateSignFiles_SignUserId",
                table: "UserTemplateSignFiles",
                column: "SignUserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserTemplateSignFiles_TemplateSignFileId",
                table: "UserTemplateSignFiles",
                column: "TemplateSignFileId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserTemplateSignFiles");

            migrationBuilder.AddColumn<Guid>(
                name: "SignUserId",
                table: "TemplateSignFiles",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_TemplateSignFiles_SignUserId",
                table: "TemplateSignFiles",
                column: "SignUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_TemplateSignFiles_Users_SignUserId",
                table: "TemplateSignFiles",
                column: "SignUserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
