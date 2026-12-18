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
    public class RegionServiceTests
    {
        private ApplicationDbContext dbContext = null!;
        private IRegionService regionService = null!;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            dbContext = new ApplicationDbContext(options);
            regionService = new RegionService(dbContext);
        }

        [TearDown]
        public void TearDown()
        {
            dbContext.Dispose();
        }

        [Test]
        public async Task GetAllRegionsAsync_ShouldReturnAllRegions()
        {
            await dbContext.Regions.AddRangeAsync(
                new Region { Id = 1, Name = "Рила" },
                new Region { Id = 2, Name = "Пирин" }
            );
            await dbContext.SaveChangesAsync();

            var result = await regionService.GetAllRegionsAsync();

            Assert.That(result.Count(), Is.EqualTo(2));
        }

        [Test]
        public async Task CreateRegionAsync_WithValidName_ShouldReturnTrueAndAddRegion()
        {
            bool created = await regionService.CreateRegionAsync("  Родопи  ");

            Assert.That(created, Is.True);
            Assert.That(await dbContext.Regions.CountAsync(), Is.EqualTo(1));
            var region = await dbContext.Regions.FirstAsync();
            Assert.That(region.Name, Is.EqualTo("Родопи"));
        }

        [Test]
        [TestCase("")]
        [TestCase("   ")]
        [TestCase("АБ")]
        [TestCase("МногоДългоИмеНаГеографскиРегионНадДвадесетСимвола")]
        public async Task CreateRegionAsync_WithInvalidName_ShouldReturnFalse(string invalidName)
        {
            bool created = await regionService.CreateRegionAsync(invalidName);

            Assert.That(created, Is.False);
            Assert.That(await dbContext.Regions.CountAsync(), Is.EqualTo(0));
        }

        [Test]
        public async Task CreateRegionAsync_WithDuplicateName_ShouldReturnFalse()
        {
            await dbContext.Regions.AddAsync(new Region { Id = 1, Name = "Рила" });
            await dbContext.SaveChangesAsync();

            bool created = await regionService.CreateRegionAsync("Рила");

            Assert.That(created, Is.False);
            Assert.That(await dbContext.Regions.CountAsync(), Is.EqualTo(1));
        }

        [Test]
        public async Task GetRegionByIdAsync_WhenExists_ShouldReturnRegion()
        {
            await dbContext.Regions.AddAsync(new Region { Id = 5, Name = "Сакар" });
            await dbContext.SaveChangesAsync();

            var region = await regionService.GetRegionByIdAsync(5);

            Assert.That(region, Is.Not.Null);
            Assert.That(region!.Name, Is.EqualTo("Сакар"));
        }

        [Test]
        public async Task GetRegionByIdAsync_WhenNotExists_ShouldReturnNull()
        {
            var region = await regionService.GetRegionByIdAsync(999);

            Assert.That(region, Is.Null);
        }

        [Test]
        public async Task UpdateRegionAsync_WithValidData_ShouldReturnTrueAndUpdateName()
        {
            await dbContext.Regions.AddAsync(new Region { Id = 1, Name = "Старо име" });
            await dbContext.SaveChangesAsync();

            bool updated = await regionService.UpdateRegionAsync(1, "  Ново име  ");

            Assert.That(updated, Is.True);
            var region = await dbContext.Regions.FindAsync(1);
            Assert.That(region!.Name, Is.EqualTo("Ново име"));
        }

        [Test]
        public async Task UpdateRegionAsync_WhenRegionNotFoundOrInvalidName_ShouldReturnFalse()
        {
            await dbContext.Regions.AddAsync(new Region { Id = 1, Name = "Рила" });
            await dbContext.SaveChangesAsync();

            bool invalidNameResult = await regionService.UpdateRegionAsync(1, "АБ");
            bool missingIdResult = await regionService.UpdateRegionAsync(99, "Пирин");

            Assert.That(invalidNameResult, Is.False);
            Assert.That(missingIdResult, Is.False);
        }

        [Test]
        public async Task DeleteRegionAsync_WhenNoActiveDestinations_ShouldReturnTrueAndRemove()
        {
            await dbContext.Regions.AddAsync(new Region { Id = 1, Name = "Странджа" });
            await dbContext.SaveChangesAsync();

            bool deleted = await regionService.DeleteRegionAsync(1);

            Assert.That(deleted, Is.True);
            Assert.That(await dbContext.Regions.CountAsync(), Is.EqualTo(0));
        }

        [Test]
        public async Task DeleteRegionAsync_WhenHasActiveDestinations_ShouldReturnFalseAndKeepRegion()
        {
            await dbContext.Regions.AddAsync(new Region { Id = 1, Name = "Рила" });
            await dbContext.Destinations.AddAsync(new Destination
            {
                Id = 1,
                Title = "Седемте рилски езера",
                Description = "Описание на дестинацията",
                RegionId = 1,
                CategoryId = 1,
                PublisherId = "user-1",
                PublishedOn = DateTime.Now,
                IsDeleted = false
            });
            await dbContext.SaveChangesAsync();

            bool deleted = await regionService.DeleteRegionAsync(1);

            Assert.That(deleted, Is.False);
            Assert.That(await dbContext.Regions.CountAsync(), Is.EqualTo(1));
        }

        [Test]
        public async Task DeleteRegionAsync_WhenRegionNotExists_ShouldReturnFalse()
        {
            bool deleted = await regionService.DeleteRegionAsync(404);

            Assert.That(deleted, Is.False);
        }
    }
}
