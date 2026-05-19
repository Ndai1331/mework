using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class long_v42 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SigningFiles",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SenderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Receiver1Id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Receiver2Id = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    SentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    X1 = table.Column<int>(type: "int", nullable: true),
                    Y1 = table.Column<int>(type: "int", nullable: true),
                    X2 = table.Column<int>(type: "int", nullable: true),
                    Y2 = table.Column<int>(type: "int", nullable: true),
                    DocumentFileId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SigningFiles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SigningFiles_DocumentFiles_DocumentFileId",
                        column: x => x.DocumentFileId,
                        principalTable: "DocumentFiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SigningFiles_Users_Receiver1Id",
                        column: x => x.Receiver1Id,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SigningFiles_Users_Receiver2Id",
                        column: x => x.Receiver2Id,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SigningFiles_Users_SenderId",
                        column: x => x.SenderId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SigningFiles_DocumentFileId",
                table: "SigningFiles",
                column: "DocumentFileId");

            migrationBuilder.CreateIndex(
                name: "IX_SigningFiles_Receiver1Id",
                table: "SigningFiles",
                column: "Receiver1Id");

            migrationBuilder.CreateIndex(
                name: "IX_SigningFiles_Receiver2Id",
                table: "SigningFiles",
                column: "Receiver2Id");

            migrationBuilder.CreateIndex(
                name: "IX_SigningFiles_SenderId",
                table: "SigningFiles",
                column: "SenderId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SigningFiles");
        }
    }
}
