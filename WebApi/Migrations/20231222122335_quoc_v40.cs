using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class quoc_v40 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TransactionId",
                table: "Appointments",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "VNPayLogs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VnpTmnCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VnpTxnRef = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VnpTranCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VnpTranNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VnpAmount = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VnpBankCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PatientId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VNPayLogs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VNPayLogs_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VNPayLogs_Users_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "Users",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_VNPayLogs_Users_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Users",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_VNPayLogs_CreatedBy",
                table: "VNPayLogs",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_VNPayLogs_ModifiedBy",
                table: "VNPayLogs",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_VNPayLogs_PatientId",
                table: "VNPayLogs",
                column: "PatientId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VNPayLogs");

            migrationBuilder.DropColumn(
                name: "TransactionId",
                table: "Appointments");
        }
    }
}
