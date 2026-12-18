using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DestinationVerse.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedAlbumsPhotosAndComments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Albums",
                columns: new[] { "Id", "CreatedOn", "Description", "DestinationId", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Панорамни кадри от циркуса на Седемте рилски езера.", 1, "Ледниковите езера отвисоко" },
                    { 2, new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "Изкачване към връх Вихрен и гледки към Казаните.", 2, "Мраморното било на Пирин" }
                });

            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id", "AuthorId", "CreatedOn", "DestinationId", "Rating", "Text" },
                values: new object[,]
                {
                    { 1, "admin-user-static-id-001", new DateTime(2026, 12, 18, 10, 0, 0, 0, DateTimeKind.Unspecified), 1, 5, "Невероятна панорама към всичките седем езера! Препоръчвам ранно тръгване сутрин." },
                    { 2, "admin-user-static-id-001", new DateTime(2026, 12, 18, 10, 15, 0, 0, DateTimeKind.Unspecified), 2, 5, "Впечатляващ връх с кристална видимост към целия Пирин. Изисква добра планинска екипировка." },
                    { 3, "admin-user-static-id-001", new DateTime(2026, 12, 18, 10, 30, 0, 0, DateTimeKind.Unspecified), 3, 4, "Уникално подземно изживяване и внушителен водопад в Триградското ждрело." }
                });

            migrationBuilder.InsertData(
                table: "DestinationPhotos",
                columns: new[] { "Id", "AlbumId", "Caption", "DestinationId", "ImageUrl", "UploadedOn" },
                values: new object[,]
                {
                    { 103, null, "Входът на пещера Дяволското гърло", 3, "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/bf/Devil%27s_Throat_Cave_01.jpg/250px-Devil%27s_Throat_Cave_01.jpg", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 101, 1, "Поглед от билото към езерата", 1, "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/e7/Pogled_kum_ezerata_ot_biloto.JPG", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) },
                    { 102, 2, "Северната стена на Вихрен", 2, "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTpDtKBo2xUb7n8PJjoX-Hre4Mc0RzQkXXPQi6YJBud_h9KhgdGyCeovEKo&s=10", new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "DestinationPhotos",
                keyColumn: "Id",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "DestinationPhotos",
                keyColumn: "Id",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "DestinationPhotos",
                keyColumn: "Id",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Albums",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
