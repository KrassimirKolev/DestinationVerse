using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DestinationVerse.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedImageUrls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 1,
                column: "CoverImageUrl",
                value: "https://wikimedia.org");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 2,
                column: "CoverImageUrl",
                value: "https://wikimedia.org");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 3,
                column: "CoverImageUrl",
                value: "https://wikimedia.org");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 1,
                column: "CoverImageUrl",
                value: "https://unsplash.com");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 2,
                column: "CoverImageUrl",
                value: "https://unsplash.com");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 3,
                column: "CoverImageUrl",
                value: "https://unsplash.com");
        }
    }
}
