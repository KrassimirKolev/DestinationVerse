using DestinationVerse.Data;
using DestinationVerse.Data.Entities;
using DestinationVerse.Services;
using DestinationVerse.Services.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace DestinationVerse.Tests
{
    [TestFixture]
    public class CommentServiceTests
    {
        private ApplicationDbContext dbContext = null!;
        private ICommentService commentService = null!;

        [SetUp]
        public void SetUp()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            dbContext = new ApplicationDbContext(options);
            commentService = new CommentService(dbContext);
        }

        [TearDown]
        public void TearDown()
        {
            dbContext.Dispose();
        }

        [Test]
        public async Task AddCommentAsync_ShouldPersistCommentWithCreatedOn()
        {
            var comment = new Comment
            {
                Text = "Страхотна природа и чист въздух!",
                Rating = 5,
                DestinationId = 1,
                AuthorId = "user-1"
            };

            await commentService.AddCommentAsync(comment);

            Assert.That(await dbContext.Comments.CountAsync(), Is.EqualTo(1));
            var saved = await dbContext.Comments.FirstAsync();
            Assert.That(saved.Text, Is.EqualTo("Страхотна природа и чист въздух!"));
            Assert.That(saved.Rating, Is.EqualTo(5));
        }

        [Test]
        public async Task GetCommentsByDestinationIdAsync_ShouldReturnOrderedNewestFirst()
        {
            var user = new IdentityUser { Id = "user-1", UserName = "ivan@test.com" };
            await dbContext.Users.AddAsync(user);

            await dbContext.Comments.AddRangeAsync(
                new Comment
                {
                    Id = 1,
                    Text = "Първи отзив",
                    Rating = 4,
                    DestinationId = 10,
                    AuthorId = "user-1",
                    CreatedOn = new DateTime(2026, 12, 17, 10, 0, 0)
                },
                new Comment
                {
                    Id = 2,
                    Text = "Втори по-нов отзив",
                    Rating = 5,
                    DestinationId = 10,
                    AuthorId = "user-1",
                    CreatedOn = new DateTime(2026, 12, 18, 12, 0, 0)
                },
                new Comment
                {
                    Id = 3,
                    Text = "Отзив за друга дестинация",
                    Rating = 3,
                    DestinationId = 20,
                    AuthorId = "user-1",
                    CreatedOn = DateTime.Now
                }
            );
            await dbContext.SaveChangesAsync();

            var comments = (await commentService.GetCommentsByDestinationIdAsync(10)).ToList();

            Assert.That(comments.Count, Is.EqualTo(2));
            Assert.That(comments[0].Id, Is.EqualTo(2));
            Assert.That(comments[1].Id, Is.EqualTo(1));
        }

        [Test]
        public async Task GetCommentByIdAsync_WhenExists_ShouldReturnComment()
        {
            await dbContext.Comments.AddAsync(new Comment
            {
                Id = 7,
                Text = "Тестов коментар",
                Rating = 4,
                DestinationId = 1,
                AuthorId = "user-1"
            });
            await dbContext.SaveChangesAsync();

            var comment = await commentService.GetCommentByIdAsync(7);

            Assert.That(comment, Is.Not.Null);
            Assert.That(comment!.Text, Is.EqualTo("Тестов коментар"));
        }

        [Test]
        public async Task GetCommentByIdAsync_WhenNotExists_ShouldReturnNull()
        {
            var comment = await commentService.GetCommentByIdAsync(999);

            Assert.That(comment, Is.Null);
        }

        [Test]
        public async Task DeleteCommentAsync_WhenExists_ShouldRemoveComment()
        {
            await dbContext.Comments.AddAsync(new Comment
            {
                Id = 3,
                Text = "Коментар за триене",
                Rating = 2,
                DestinationId = 1,
                AuthorId = "user-1"
            });
            await dbContext.SaveChangesAsync();

            await commentService.DeleteCommentAsync(3);

            Assert.That(await dbContext.Comments.CountAsync(), Is.EqualTo(0));
        }

        [Test]
        public async Task GetAverageRatingAsync_WhenNoComments_ShouldReturnZero()
        {
            double avg = await commentService.GetAverageRatingAsync(1);

            Assert.That(avg, Is.EqualTo(0.0));
        }

        [Test]
        public async Task GetAverageRatingAsync_ShouldUseOnlyLatestRatingPerUniqueUser()
        {
            await dbContext.Comments.AddRangeAsync(
                new Comment
                {
                    Id = 1,
                    Text = "Стара оценка от user-1",
                    Rating = 1,
                    DestinationId = 5,
                    AuthorId = "user-1",
                    CreatedOn = new DateTime(2026, 12, 17, 10, 0, 0)
                },
                new Comment
                {
                    Id = 2,
                    Text = "Нова обновена оценка от user-1",
                    Rating = 5,
                    DestinationId = 5,
                    AuthorId = "user-1",
                    CreatedOn = new DateTime(2026, 12, 18, 10, 0, 0)
                },
                new Comment
                {
                    Id = 3,
                    Text = "Оценка от user-2",
                    Rating = 3,
                    DestinationId = 5,
                    AuthorId = "user-2",
                    CreatedOn = new DateTime(2026, 12, 18, 11, 0, 0)
                }
            );
            await dbContext.SaveChangesAsync();

            double avg = await commentService.GetAverageRatingAsync(5);

            // Последната оценка на user-1 е 5, на user-2 е 3 => (5 + 3) / 2 = 4.0
            Assert.That(avg, Is.EqualTo(4.0));
        }
    }
}
