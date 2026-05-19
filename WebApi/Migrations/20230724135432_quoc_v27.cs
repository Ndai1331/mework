using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApi.Migrations
{
    public partial class quoc_v27 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
			migrationBuilder.CreateTable(
                name: "DoctorServices",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DoctorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ServiceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ODX = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    IsDefault = table.Column<bool>(type: "bit", nullable: false),
                    IsVisibled = table.Column<bool>(type: "bit", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    ModifiedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DoctorServices", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DoctorServices_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DoctorServices_Users_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DoctorServices_Users_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DoctorServices_Users_ModifiedBy",
                        column: x => x.ModifiedBy,
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

			migrationBuilder.CreateIndex(
                name: "IX_DoctorServices_CreatedBy",
                table: "DoctorServices",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorServices_DoctorId",
                table: "DoctorServices",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorServices_ModifiedBy",
                table: "DoctorServices",
                column: "ModifiedBy");

            migrationBuilder.CreateIndex(
                name: "IX_DoctorServices_ServiceId",
                table: "DoctorServices",
                column: "ServiceId");


			migrationBuilder.InsertData(
				table: "DoctorInfos",
				columns: new[] { "Id", "Biography", "CreatedBy", "CreatedDate", "DoctorId", "ImageId", "IsVisibled", "ModifiedBy", "ModifiedDate", "ODX", "Profile", "Skills" },
				values: new object[,]
				{
					{ new Guid("04b7c5c2-9cf3-4da6-bc79-434c82960d48"), null, null, new DateTime(2023, 7, 22, 16, 42, 35, 771, DateTimeKind.Local).AddTicks(9445), new Guid("6a62315d-097c-45a8-d9b1-08db5ffbf397"), null, true, null, new DateTime(2023, 7, 22, 16, 42, 35, 771, DateTimeKind.Local).AddTicks(9445), 0, null, null },
					{ new Guid("c9100296-fc62-4631-a817-7ad833c12962"), null, null, new DateTime(2023, 7, 22, 16, 42, 35, 771, DateTimeKind.Local).AddTicks(9446), new Guid("2aa196bf-9787-4a6b-c461-08db60ef5e1f"), null, true, null, new DateTime(2023, 7, 22, 16, 42, 35, 771, DateTimeKind.Local).AddTicks(9447), 0, null, null },
					{ new Guid("66108353-0d0e-44dd-a918-7215aeb32dd5"), null, null, new DateTime(2023, 7, 22, 16, 42, 35, 771, DateTimeKind.Local).AddTicks(9448), new Guid("28c36bdb-7293-4254-6679-08db65640d67"), null, true, null, new DateTime(2023, 7, 22, 16, 42, 35, 771, DateTimeKind.Local).AddTicks(9448), 0, null, null },
					{ new Guid("70ed6fe6-94de-4205-b885-be9fbc7059cc"), null, null, new DateTime(2023, 7, 22, 16, 42, 35, 771, DateTimeKind.Local).AddTicks(9443), new Guid("8d79f37a-b991-47c5-81e0-08db529bb779"), null, true, null, new DateTime(2023, 7, 22, 16, 42, 35, 771, DateTimeKind.Local).AddTicks(9443), 0, null, null },
					{ new Guid("3bd49ed0-a434-44aa-a484-1c02c3766813"), null, null, new DateTime(2023, 7, 22, 16, 42, 35, 771, DateTimeKind.Local).AddTicks(9388), new Guid("2c5d8b4c-1a33-4053-d835-08db5137becb"), null, true, null, new DateTime(2023, 7, 22, 16, 42, 35, 771, DateTimeKind.Local).AddTicks(9397), 0, null, null }
				});
		}

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DoctorServices");
		}
	}
}
