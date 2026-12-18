using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using DestinationVerse.Data.Entities;
using System;

namespace DestinationVerse.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Region> Regions { get; set; } = null!;
        public DbSet<Destination> Destinations { get; set; } = null!;
        public DbSet<UserDestination> UsersDestinations { get; set; } = null!;
        public DbSet<Comment> Comments { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<DestinationPhoto> DestinationPhotos { get; set; } = null!;
        public DbSet<DestinationVisit> DestinationVisits { get; set; } = null!;
        public DbSet<Album> Albums { get; set; } = null!;



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<UserDestination>()
                .HasKey(ud => new { ud.UserId, ud.DestinationId });

            builder.Entity<UserDestination>()
                .HasOne(ud => ud.Destination)
                .WithMany(d => d.UsersDestinations)
                .HasForeignKey(ud => ud.DestinationId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Region>().HasData(
                new Region { Id = 1, Name = "Рила" },
                new Region { Id = 2, Name = "Пирин" },
                new Region { Id = 3, Name = "Родопи" },
                new Region { Id = 4, Name = "Стара Планина" }
            );

            builder.Entity<Destination>()
                .HasOne(d => d.Category)
                .WithMany(c => c.Destinations)
                .HasForeignKey(d => d.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Планини и върхове" },
                new Category { Id = 2, Name = "Езера и водопади" },
                new Category { Id = 3, Name = "Пещери и скални феномени" },
                new Category { Id = 4, Name = "Исторически обекти" }
            );

            builder.Entity<DestinationPhoto>()
                   .HasOne(p => p.Destination)
                   .WithMany(d => d.Photos)
                   .HasForeignKey(p => p.DestinationId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Album>()
                   .HasOne(a => a.Destination)
                   .WithMany(d => d.Albums)
                   .HasForeignKey(a => a.DestinationId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<DestinationPhoto>()
                .HasOne(p => p.Album)
                .WithMany(a => a.Photos)
                .HasForeignKey(p => p.AlbumId)
                .OnDelete(DeleteBehavior.NoAction);


            builder.Entity<DestinationVisit>()
                   .HasKey(dv => new { dv.UserId, dv.DestinationId });

            builder.Entity<DestinationVisit>()
                .HasOne(dv => dv.Destination)
                .WithMany(d => d.Visits)
                .HasForeignKey(dv => dv.DestinationId)
                .OnDelete(DeleteBehavior.Restrict);


            string adminUserId = "admin-user-static-id-001";
            string adminRoleId = "admin-role-static-id-001";
            string userRoleId = "user-role-static-id-002";

            var adminUser = new IdentityUser
            {
                Id = adminUserId,
                UserName = "admin@destinationverse.com",
                NormalizedUserName = "ADMIN@DESTINATIONVERSE.COM",
                Email = "admin@destinationverse.com",
                NormalizedEmail = "ADMIN@DESTINATIONVERSE.COM",
                EmailConfirmed = true,
                SecurityStamp = "STATIC-SECURITY-STAMP-001",
                ConcurrencyStamp = "STATIC-CONCURRENCY-STAMP-001",
                PasswordHash = "AQAAAAIAAYagAAAAEHUmeKUxXQn/Vmi9ondm5EZ9Cd3JIw3XWBvpSV2rmR1BZxg6v+abCHR21j8rBN9rsg=="
            };

            builder.Entity(typeof(IdentityUser)).HasData(adminUser);

            var adminRole = new IdentityRole { Id = adminRoleId, Name = "Administrator", NormalizedName = "ADMINISTRATOR" };
            var userRole = new IdentityRole { Id = userRoleId, Name = "User", NormalizedName = "USER" };
            builder.Entity(typeof(IdentityRole)).HasData(adminRole, userRole);

            var adminUserRole = new IdentityUserRole<string> { UserId = adminUserId, RoleId = adminRoleId };
            builder.Entity(typeof(IdentityUserRole<string>)).HasData(adminUserRole);

            builder.Entity<Destination>().HasData(
                new Destination
                {
                    Id = 1,
                    Title = "Седемте рилски езера",
                    Description = "Група езера с ледников произход, разположени в Северозападна Рила. Най-посещаваната езерна група в България, включваща Сълзата, Окото, Бъбрека, Близнака, Трилистника, Рибното и Долното езеро.",
                    CoverImageUrl = "https://upload.wikimedia.org/wikipedia/commons/e/e7/Pogled_kum_ezerata_ot_biloto.JPG",
                    RegionId = 1,
                    CategoryId = 2,
                    PublisherId = adminUserId,
                    PublishedOn = new DateTime(2026, 10, 26),
                    IsDeleted = false
                },
                new Destination
                {
                    Id = 2,
                    Title = "Връх Вихрен",
                    Description = "Най-високият връх на Пирин планина със своите 2914 метра. Разположен е в северния дял на планината и предлага спиращи дъха панорамни гледки към мраморните била и дълбоките циркуси наоколо.",
                    CoverImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/b0/Vihren%2C_Pirin_National_Park_01.JPG/1920px-Vihren%2C_Pirin_National_Park_01.JPG",
                    RegionId = 2,
                    CategoryId = 1,
                    PublisherId = adminUserId,
                    PublishedOn = new DateTime(2026, 10, 26),
                    IsDeleted = false
                },
                new Destination
                {
                    Id = 3,
                    Title = "Дяволското гърло",
                    Description = "Мистична пещера в Родопите, разположена в Триградското ждрело. Известна е с огромната си зала и подземния водопад, който според легендите е пътят, по който Орфей слиза в Подземното царство.",
                    CoverImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/bf/Devil%27s_Throat_Cave_01.jpg/250px-Devil%27s_Throat_Cave_01.jpg",
                    RegionId = 3,
                    CategoryId = 3,
                    PublisherId = adminUserId,
                    PublishedOn = new DateTime(2026, 10, 26),
                    IsDeleted = false
                }
            );

            builder.Entity<Comment>()
                .HasOne(c => c.Destination)
                .WithMany()
                .HasForeignKey(c => c.DestinationId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Comment>()
                .HasOne(c => c.Author)
                .WithMany()
                .HasForeignKey(c => c.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Album>().HasData(
                new Album
                {
                    Id = 1,
                    Title = "Ледниковите езера отвисоко",
                    Description = "Панорамни кадри от циркуса на Седемте рилски езера.",
                    CreatedOn = new DateTime(2026, 12, 18),
                    DestinationId = 1
                },
                new Album
                {
                    Id = 2,
                    Title = "Мраморното било на Пирин",
                    Description = "Изкачване към връх Вихрен и гледки към Казаните.",
                    CreatedOn = new DateTime(2026, 12, 18),
                    DestinationId = 2
                }
            );

            builder.Entity<DestinationPhoto>().HasData(
                new DestinationPhoto
                {
                    Id = 101,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/e/e7/Pogled_kum_ezerata_ot_biloto.JPG",
                    Caption = "Поглед от билото към езерата",
                    UploadedOn = new DateTime(2026, 12, 18),
                    DestinationId = 1,
                    AlbumId = 1
                },
                new DestinationPhoto
                {
                    Id = 102,
                    ImageUrl = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTpDtKBo2xUb7n8PJjoX-Hre4Mc0RzQkXXPQi6YJBud_h9KhgdGyCeovEKo&s=10",
                    Caption = "Северната стена на Вихрен",
                    UploadedOn = new DateTime(2026, 12, 18),
                    DestinationId = 2,
                    AlbumId = 2
                },
                new DestinationPhoto
                {
                    Id = 103,
                    ImageUrl = "https://thumb.wikimedia.org/wikipedia/commons/thumb/b/bf/Devil%27s_Throat_Cave_01.jpg/250px-Devil%27s_Throat_Cave_01.jpg",
                    Caption = "Входът на пещера Дяволското гърло",
                    UploadedOn = new DateTime(2026, 12, 18),
                    DestinationId = 3,
                    AlbumId = null
                }
            );

            builder.Entity<Comment>().HasData(
                new Comment
                {
                    Id = 1,
                    Text = "Невероятна панорама към всичките седем езера! Препоръчвам ранно тръгване сутрин.",
                    Rating = 5,
                    CreatedOn = new DateTime(2026, 12, 18, 10, 0, 0),
                    DestinationId = 1,
                    AuthorId = adminUserId
                },
                new Comment
                {
                    Id = 2,
                    Text = "Впечатляващ връх с кристална видимост към целия Пирин. Изисква добра планинска екипировка.",
                    Rating = 5,
                    CreatedOn = new DateTime(2026, 12, 18, 10, 15, 0),
                    DestinationId = 2,
                    AuthorId = adminUserId
                },
                new Comment
                {
                    Id = 3,
                    Text = "Уникално подземно изживяване и внушителен водопад в Триградското ждрело.",
                    Rating = 4,
                    CreatedOn = new DateTime(2026, 12, 18, 10, 30, 0),
                    DestinationId = 3,
                    AuthorId = adminUserId
                }
            );

        }
    }
}
