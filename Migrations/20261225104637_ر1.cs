using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MousqeNeed.Migrations
{
    /// <inheritdoc />
    public partial class ر1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TBMosques",
                columns: table => new
                {
                    MosqueID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Address = table.Column<string>(type: "nvarchar(35)", maxLength: 35, nullable: false),
                    MosqueName = table.Column<string>(type: "nvarchar(35)", maxLength: 35, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBMosques", x => x.MosqueID);
                });

            migrationBuilder.CreateTable(
                name: "TBRoles",
                columns: table => new
                {
                    RoleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoleName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBRoles", x => x.RoleID);
                });

            migrationBuilder.CreateTable(
                name: "TBUsers",
                columns: table => new
                {
                    UserID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RoleID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBUsers", x => x.UserID);
                    table.ForeignKey(
                        name: "FK_TBUsers_TBRoles_RoleID",
                        column: x => x.RoleID,
                        principalTable: "TBRoles",
                        principalColumn: "RoleID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TBDonors",
                columns: table => new
                {
                    DonorID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DEmail = table.Column<string>(type: "nvarchar(35)", maxLength: 35, nullable: false),
                    DFullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Dphone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBDonors", x => x.DonorID);
                    table.ForeignKey(
                        name: "FK_TBDonors_TBUsers_UserID",
                        column: x => x.UserID,
                        principalTable: "TBUsers",
                        principalColumn: "UserID");
                });

            migrationBuilder.CreateTable(
                name: "TBEmployees",
                columns: table => new
                {
                    EmployeeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    E_Email = table.Column<string>(type: "nvarchar(35)", maxLength: 35, nullable: false),
                    EFullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ephone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    JobTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBEmployees", x => x.EmployeeID);
                    table.ForeignKey(
                        name: "FK_TBEmployees_TBUsers_UserID",
                        column: x => x.UserID,
                        principalTable: "TBUsers",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TBMosqueRepresentatives",
                columns: table => new
                {
                    MosqueRepresentativeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MR_Email = table.Column<string>(type: "nvarchar(35)", maxLength: 35, nullable: false),
                    PassWordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MRFullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MRphone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MosqueID = table.Column<int>(type: "int", nullable: false),
                    UserID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBMosqueRepresentatives", x => x.MosqueRepresentativeID);
                    table.ForeignKey(
                        name: "FK_TBMosqueRepresentatives_TBMosques_MosqueID",
                        column: x => x.MosqueID,
                        principalTable: "TBMosques",
                        principalColumn: "MosqueID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TBMosqueRepresentatives_TBUsers_UserID",
                        column: x => x.UserID,
                        principalTable: "TBUsers",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TBRequests",
                columns: table => new
                {
                    RequestID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    ImagePath = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    MosqueRepresentativeID = table.Column<int>(type: "int", nullable: false),
                    EmployeeID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBRequests", x => x.RequestID);
                    table.ForeignKey(
                        name: "FK_TBRequests_TBEmployees_EmployeeID",
                        column: x => x.EmployeeID,
                        principalTable: "TBEmployees",
                        principalColumn: "EmployeeID");
                    table.ForeignKey(
                        name: "FK_TBRequests_TBMosqueRepresentatives_MosqueRepresentativeID",
                        column: x => x.MosqueRepresentativeID,
                        principalTable: "TBMosqueRepresentatives",
                        principalColumn: "MosqueRepresentativeID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TBNeeds",
                columns: table => new
                {
                    NeedID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Description = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    SuppliedQuantity = table.Column<int>(type: "int", nullable: false),
                    RequiredQuantity = table.Column<int>(type: "int", nullable: false),
                    RequestID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBNeeds", x => x.NeedID);
                    table.ForeignKey(
                        name: "FK_TBNeeds_TBRequests_RequestID",
                        column: x => x.RequestID,
                        principalTable: "TBRequests",
                        principalColumn: "RequestID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TBContributions",
                columns: table => new
                {
                    ContributionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContributionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Qunatity = table.Column<int>(type: "int", nullable: false),
                    DonorID = table.Column<int>(type: "int", nullable: false),
                    NeedID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TBContributions", x => x.ContributionID);
                    table.ForeignKey(
                        name: "FK_TBContributions_TBDonors_DonorID",
                        column: x => x.DonorID,
                        principalTable: "TBDonors",
                        principalColumn: "DonorID");
                    table.ForeignKey(
                        name: "FK_TBContributions_TBNeeds_NeedID",
                        column: x => x.NeedID,
                        principalTable: "TBNeeds",
                        principalColumn: "NeedID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_TBContributions_DonorID",
                table: "TBContributions",
                column: "DonorID");

            migrationBuilder.CreateIndex(
                name: "IX_TBContributions_NeedID",
                table: "TBContributions",
                column: "NeedID");

            migrationBuilder.CreateIndex(
                name: "IX_TBDonors_UserID",
                table: "TBDonors",
                column: "UserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TBEmployees_UserID",
                table: "TBEmployees",
                column: "UserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TBMosqueRepresentatives_MosqueID",
                table: "TBMosqueRepresentatives",
                column: "MosqueID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TBMosqueRepresentatives_UserID",
                table: "TBMosqueRepresentatives",
                column: "UserID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TBNeeds_RequestID",
                table: "TBNeeds",
                column: "RequestID");

            migrationBuilder.CreateIndex(
                name: "IX_TBRequests_EmployeeID",
                table: "TBRequests",
                column: "EmployeeID");

            migrationBuilder.CreateIndex(
                name: "IX_TBRequests_MosqueRepresentativeID",
                table: "TBRequests",
                column: "MosqueRepresentativeID");

            migrationBuilder.CreateIndex(
                name: "IX_TBUsers_RoleID",
                table: "TBUsers",
                column: "RoleID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TBContributions");

            migrationBuilder.DropTable(
                name: "TBDonors");

            migrationBuilder.DropTable(
                name: "TBNeeds");

            migrationBuilder.DropTable(
                name: "TBRequests");

            migrationBuilder.DropTable(
                name: "TBEmployees");

            migrationBuilder.DropTable(
                name: "TBMosqueRepresentatives");

            migrationBuilder.DropTable(
                name: "TBMosques");

            migrationBuilder.DropTable(
                name: "TBUsers");

            migrationBuilder.DropTable(
                name: "TBRoles");
        }
    }
}
