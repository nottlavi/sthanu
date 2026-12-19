using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sthanu.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FilterUniqueDinToSuccessLogs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DonationLogs_DonationIdNumber",
                table: "DonationLogs");

            migrationBuilder.CreateIndex(
                name: "IX_DonationLogs_DonationIdNumber",
                table: "DonationLogs",
                column: "DonationIdNumber",
                unique: true,
                filter: "\"Status\" = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_DonationLogs_DonationIdNumber",
                table: "DonationLogs");

            migrationBuilder.CreateIndex(
                name: "IX_DonationLogs_DonationIdNumber",
                table: "DonationLogs",
                column: "DonationIdNumber",
                unique: true);
        }
    }
}
