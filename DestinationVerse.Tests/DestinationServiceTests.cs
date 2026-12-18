using DestinationVerse.Data;
using DestinationVerse.Data.Entities;
using DestinationVerse.Services;
using DestinationVerse.Services.Contracts;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace DestinationVerse.Tests
{
    [TestFixture]
    public class DestinationServiceTests
    {
        private ApplicationDbContext dbContext = null!;
        private IDestinationService destinationService = null!;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            dbContext = new ApplicationDbContext(options);
            destinationService = new DestinationService(dbContext);
        }

        [TearDown]
        public void TearDown()
        {
            dbContext.Dispose();
        }

        private async Task SeedBasicDataAsync()
        {
            var r1 = new Region { Id = 1, Name = "Рила" };
            var r2 = new Region { Id = 2, Name = "Пирин" };
            var c1 = new Category { Id = 1, Name = "Планини" };
            var c2 = new Category { Id = 2, Name = "Езера" };

            await dbContext.Regions.AddRangeAsync(r1, r2);
            await dbContext.Categories.AddRangeAsync(c1, c2);

            await dbContext.Destinations.AddRangeAsync(
                new Destination
                {
                    Id = 1,
                    Title = "Седемте рилски езера",
                    Description = "Красиви ледникови езера в Рила",
                    RegionId = 1,
                    CategoryId = 2,
                    PublisherId = "user-1",
                    PublishedOn = new DateTime(2026, 12, 10),
                    IsDeleted = false
                },
                new Destination
                {
                    Id = 2,
                    Title = "Връх Вихрен",
                    Description = "Най-високият връх в Пирин",
                    RegionId = 2,
                    CategoryId = 1,
                    PublisherId = "user-2",
                    PublishedOn = new DateTime(2026, 12, 15),
                    IsDeleted = false
                },
                new Destination
                {
                    Id = 3,
                    Title = "Изтрита дестинация",
                    Description = "Не трябва да се вижда",
                    RegionId = 1,
                    CategoryId = 1,
                    PublisherId = "user-1",
                    PublishedOn = new DateTime(2026, 12, 16),
                    IsDeleted = true
                }
            );

            await dbContext.SaveChangesAsync();
        }

        [Test]
        public async Task GetAllAvailableDestinationsAsync_ShouldExcludeDeletedDestinations()
        {
            await SeedBasicDataAsync();

            var result = (await destinationService.GetAllAvailableDestinationsAsync()).ToList();

            Assert.That(result.Count, Is.EqualTo(2));
            Assert.That(result.Any(d => d.Id == 3), Is.False);
        }

        [Test]
        public async Task GetFilteredDestinationsAsync_ShouldFilterBySearchRegionCategoryAndPaginate()
        {
            await SeedBasicDataAsync();

            var (bySearch, countSearch) = await destinationService.GetFilteredDestinationsAsync("вихрен", null, null, 1, 6);
            Assert.That(countSearch, Is.EqualTo(1));
            Assert.That(bySearch.First().Title, Is.EqualTo("Връх Вихрен"));

            var (byRegionAndCat, countRegionCat) = await destinationService.GetFilteredDestinationsAsync(null, 1, 2, 1, 6);
            Assert.That(countRegionCat, Is.EqualTo(1));
            Assert.That(byRegionAndCat.First().Id, Is.EqualTo(1));

            var (paged, totalCount) = await destinationService.GetFilteredDestinationsAsync(null, null, null, 2, 1);
            Assert.That(totalCount, Is.EqualTo(2));
            Assert.That(paged.Count(), Is.EqualTo(1));
            Assert.That(paged.First().Id, Is.EqualTo(1));
        }

        [Test]
        public async Task GetTopRatedDestinationsAsync_ShouldReturnOrderedByLatestUserAverageRating()
        {
            await SeedBasicDataAsync();

            await dbContext.Comments.AddRangeAsync(
                new Comment { Id = 1, Text = "Добро", Rating = 3, DestinationId = 1, AuthorId = "u1", CreatedOn = DateTime.Now },
                new Comment { Id = 2, Text = "Уникално", Rating = 5, DestinationId = 2, AuthorId = "u1", CreatedOn = DateTime.Now }
            );
            await dbContext.SaveChangesAsync();

            var top = (await destinationService.GetTopRatedDestinationsAsync(2)).ToList();

            Assert.That(top.Count, Is.EqualTo(2));
            Assert.That(top[0].Id, Is.EqualTo(2));
            Assert.That(top[1].Id, Is.EqualTo(1));
        }

        [Test]
        public async Task AddGetUpdateAndSoftDeleteDestinationAsync_ShouldWorkProperly()
        {
            await SeedBasicDataAsync();

            var newDest = new Destination
            {
                Id = 10,
                Title = "Връх Мусала",
                Description = "Най-високият връх на Балканите",
                RegionId = 1,
                CategoryId = 1,
                PublisherId = "user-1",
                PublishedOn = DateTime.Now,
                IsDeleted = false
            };

            await destinationService.AddDestinationAsync(newDest);
            var fetched = await destinationService.GetDestinationByIdAsync(10);
            Assert.That(fetched, Is.Not.Null);
            Assert.That(fetched!.Title, Is.EqualTo("Връх Мусала"));

            fetched.Title = "Връх Мусала (Обновен)";
            await destinationService.UpdateDestinationAsync(fetched);
            var updated = await destinationService.GetDestinationByIdAsync(10);
            Assert.That(updated!.Title, Is.EqualTo("Връх Мусала (Обновен)"));

            await destinationService.DeleteDestinationAsync(10);
            var afterDelete = await destinationService.GetDestinationByIdAsync(10);
            Assert.That(afterDelete, Is.Null);
        }

        [Test]
        public async Task Favorites_AddGetAndRemove_ShouldManageUserGuide()
        {
            await SeedBasicDataAsync();

            await destinationService.AddToFavoritesAsync("user-5", 1);
            await destinationService.AddToFavoritesAsync("user-5", 1);
            await destinationService.AddToFavoritesAsync("user-5", 2);

            var favorites = (await destinationService.GetUserFavoritesAsync("user-5")).ToList();
            Assert.That(favorites.Count, Is.EqualTo(2));

            await destinationService.RemoveFromFavoritesAsync("user-5", 1);
            var afterRemove = (await destinationService.GetUserFavoritesAsync("user-5")).ToList();
            Assert.That(afterRemove.Count, Is.EqualTo(1));
            Assert.That(afterRemove[0].Id, Is.EqualTo(2));
        }

        [Test]
        public async Task Photos_AddGetAndDelete_ShouldManageGallery()
        {
            await SeedBasicDataAsync();

            await destinationService.AddPhotoAsync(1, "https://example.com", "  Панорама  ");
            var photo = await dbContext.DestinationPhotos.FirstAsync();

            var fetchedPhoto = await destinationService.GetPhotoByIdAsync(photo.Id);
            Assert.That(fetchedPhoto, Is.Not.Null);
            Assert.That(fetchedPhoto!.Caption, Is.EqualTo("Панорама"));

            await destinationService.DeletePhotoAsync(photo.Id);
            Assert.That(await destinationService.GetPhotoByIdAsync(photo.Id), Is.Null);
        }

        [Test]
        public async Task Visits_MarkAsVisitedAndGetUserVisits_ShouldAddAndUpdateVisit()
        {
            await SeedBasicDataAsync();

            await destinationService.MarkAsVisitedAsync("user-7", 1, "Първа бележка");
            await destinationService.MarkAsVisitedAsync("user-7", 1, "Обновена бележка");

            var visits = (await destinationService.GetUserVisitsAsync("user-7")).ToList();
            Assert.That(visits.Count, Is.EqualTo(1));
            Assert.That(visits[0].Note, Is.EqualTo("Обновена бележка"));
        }

        [Test]
        public async Task Categories_CrudAndProtectionWhenUsed_ShouldWorkProperly()
        {
            await SeedBasicDataAsync();

            var all = await destinationService.GetAllCategoriesAsync();
            Assert.That(all.Count(), Is.EqualTo(2));

            bool invalidCreate = await destinationService.CreateCategoryAsync("АБ");
            bool duplicateCreate = await destinationService.CreateCategoryAsync("Планини");
            bool validCreate = await destinationService.CreateCategoryAsync("  Водопади  ");

            Assert.That(invalidCreate, Is.False);
            Assert.That(duplicateCreate, Is.False);
            Assert.That(validCreate, Is.True);

            var createdCat = await dbContext.Categories.FirstAsync(c => c.Name == "Водопади");
            var byId = await destinationService.GetCategoryByIdAsync(createdCat.Id);
            Assert.That(byId, Is.Not.Null);

            bool updated = await destinationService.UpdateCategoryAsync(createdCat.Id, "Водопади и каньони");
            Assert.That(updated, Is.True);

            bool deleteUsedCategory = await destinationService.DeleteCategoryAsync(1);
            Assert.That(deleteUsedCategory, Is.False);

            bool deleteUnusedCategory = await destinationService.DeleteCategoryAsync(createdCat.Id);
            Assert.That(deleteUnusedCategory, Is.True);
        }

        [Test]
        public async Task Albums_CreateAddPhotosGetAndDelete_ShouldManageAlbumAndItsPhotos()
        {
            await SeedBasicDataAsync();

            int albumId = await destinationService.CreateAlbumAsync(1, "  Зимни кадри  ", "  Снимки от зимата  ");
            Assert.That(albumId, Is.GreaterThan(0));

            await destinationService.AddPhotosToAlbumAsync(albumId, 1, new[]
            {
                "https://example.com",
                "https://example.com",
                "https://unsplash.com"
            });

            var album = await destinationService.GetAlbumByIdAsync(albumId);
            Assert.That(album, Is.Not.Null);
            Assert.That(album!.Title, Is.EqualTo("Зимни кадри"));
            Assert.That(album.Photos.Count, Is.EqualTo(2));

            await destinationService.DeleteAlbumAsync(albumId);
            Assert.That(await destinationService.GetAlbumByIdAsync(albumId), Is.Null);
            Assert.That(await dbContext.DestinationPhotos.CountAsync(), Is.EqualTo(0));
        }

    }
}
