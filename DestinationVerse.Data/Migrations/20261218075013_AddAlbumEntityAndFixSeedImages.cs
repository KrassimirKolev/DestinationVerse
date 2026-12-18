using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DestinationVerse.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAlbumEntityAndFixSeedImages : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AlbumId",
                table: "DestinationPhotos",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Albums",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DestinationId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Albums", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Albums_Destinations_DestinationId",
                        column: x => x.DestinationId,
                        principalTable: "Destinations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 1,
                column: "CoverImageUrl",
                value: "https://upload.wikimedia.org/wikipedia/commons/e/e7/Pogled_kum_ezerata_ot_biloto.JPG");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 2,
                column: "CoverImageUrl",
                value: "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/b0/Vihren%2C_Pirin_National_Park_01.JPG/1920px-Vihren%2C_Pirin_National_Park_01.JPG");

            migrationBuilder.UpdateData(
                table: "Destinations",
                keyColumn: "Id",
                keyValue: 3,
                column: "CoverImageUrl",
                value: "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/bf/Devil%27s_Throat_Cave_01.jpg/250px-Devil%27s_Throat_Cave_01.jpg");

            migrationBuilder.CreateIndex(
                name: "IX_DestinationPhotos_AlbumId",
                table: "DestinationPhotos",
                column: "AlbumId");

            migrationBuilder.CreateIndex(
                name: "IX_Albums_DestinationId",
                table: "Albums",
                column: "DestinationId");

            migrationBuilder.AddForeignKey(
                name: "FK_DestinationPhotos_Albums_AlbumId",
                table: "DestinationPhotos",
                column: "AlbumId",
                principalTable: "Albums",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DestinationPhotos_Albums_AlbumId",
                table: "DestinationPhotos");

            migrationBuilder.DropTable(
                name: "Albums");

            migrationBuilder.DropIndex(
                name: "IX_DestinationPhotos_AlbumId",
                table: "DestinationPhotos");

            migrationBuilder.DropColumn(
                name: "AlbumId",
                table: "DestinationPhotos");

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
    }
}
