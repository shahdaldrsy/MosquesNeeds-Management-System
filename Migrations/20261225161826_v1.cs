using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MousqeNeed.Migrations
{
    /// <inheritdoc />
    public partial class v1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequiredQuantity",
                table: "TBNeeds");

            migrationBuilder.DropColumn(
                name: "SuppliedQuantity",
                table: "TBNeeds");

            migrationBuilder.DropColumn(
                name: "Qunatity",
                table: "TBContributions");

            migrationBuilder.AddColumn<decimal>(
                name: "RequiredAmount",
                table: "TBNeeds",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SuppliedAmount",
                table: "TBNeeds",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "Amount",
                table: "TBContributions",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RequiredAmount",
                table: "TBNeeds");

            migrationBuilder.DropColumn(
                name: "SuppliedAmount",
                table: "TBNeeds");

            migrationBuilder.DropColumn(
                name: "Amount",
                table: "TBContributions");

            migrationBuilder.AddColumn<int>(
                name: "RequiredQuantity",
                table: "TBNeeds",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SuppliedQuantity",
                table: "TBNeeds",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Qunatity",
                table: "TBContributions",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }
    }
}
