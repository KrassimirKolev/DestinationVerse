using DestinationVerse.Data;
using DestinationVerse.Data.Entities;
using DestinationVerse.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace DestinationVerse.Services
{
    public class DestinationService : IDestinationService
    {
        private readonly ApplicationDbContext dbContext;

        public DestinationService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Destination>> GetAllAvailableDestinationsAsync()
        {
            return await dbContext.Destinations
                .Where(d => !d.IsDeleted)
                .Include(d => d.Region)
                .Include(d => d.Category)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<(IEnumerable<Destination> Destinations, int TotalCount)> GetFilteredDestinationsAsync(
            string? searchTerm,
            int? regionId,
            int? categoryId,
            int page,
            int pageSize)
        {
            var query = dbContext.Destinations
                .Where(d => !d.IsDeleted)
                .Include(d => d.Region)
                .Include(d => d.Category)
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                string term = searchTerm.Trim().ToLower();
                query = query.Where(d =>
                    d.Title.ToLower().Contains(term) ||
                    d.Description.ToLower().Contains(term));
            }

            if (regionId.HasValue && regionId.Value > 0)
            {
                query = query.Where(d => d.RegionId == regionId.Value);
            }

            if (categoryId.HasValue && categoryId.Value > 0)
            {
                query = query.Where(d => d.CategoryId == categoryId.Value);
            }

            int totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(d => d.PublishedOn)
                .ThenByDescending(d => d.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<IEnumerable<Destination>> GetTopRatedDestinationsAsync(int count = 3)
        {
            var destinations = await dbContext.Destinations
                .Where(d => !d.IsDeleted)
                .Include(d => d.Region)
                .Include(d => d.Category)
                .AsNoTracking()
                .ToListAsync();

            var comments = await dbContext.Comments
                .AsNoTracking()
                .ToListAsync();

            var ratingsByDestination = comments
                .GroupBy(c => c.DestinationId)
                .ToDictionary(
                    g => g.Key,
                    g => g.GroupBy(c => c.AuthorId)
                          .Select(ug => ug.OrderByDescending(c => c.CreatedOn).First().Rating)
                          .Average()
                );

            return destinations
                .Where(d => ratingsByDestination.ContainsKey(d.Id))
                .OrderByDescending(d => ratingsByDestination[d.Id])
                .Take(count)
                .ToList();
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await dbContext.Categories
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await dbContext.Categories.FindAsync(id);
        }

        public async Task<bool> CreateCategoryAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 3 || name.Trim().Length > 30)
            {
                return false;
            }

            string cleanedName = name.Trim();
            bool exists = await dbContext.Categories.AnyAsync(c => c.Name == cleanedName);
            if (exists)
            {
                return false;
            }

            await dbContext.Categories.AddAsync(new Category { Name = cleanedName });
            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateCategoryAsync(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 3 || name.Trim().Length > 30)
            {
                return false;
            }

            var category = await dbContext.Categories.FindAsync(id);
            if (category == null)
            {
                return false;
            }

            category.Name = name.Trim();
            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteCategoryAsync(int id)
        {
            var category = await dbContext.Categories.FindAsync(id);
            if (category == null)
            {
                return false;
            }

            bool hasActiveDestinations = await dbContext.Destinations
                .AnyAsync(d => d.CategoryId == id && !d.IsDeleted);

            if (hasActiveDestinations)
            {
                return false;
            }

            dbContext.Categories.Remove(category);
            await dbContext.SaveChangesAsync();
            return true;
        }


        public async Task AddDestinationAsync(Destination destination)
        {
            await dbContext.Destinations.AddAsync(destination);
            await dbContext.SaveChangesAsync();
        }

        public async Task<Destination?> GetDestinationByIdAsync(int id)
        {
            return await dbContext.Destinations
                .Include(d => d.Region)
                .Include(d => d.Category)
                .Include(d => d.Photos)
                .Include(d => d.Albums)
                    .ThenInclude(a => a.Photos)
                .Include(d => d.Visits)
                .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);
        }

        public async Task UpdateDestinationAsync(Destination destination)
        {
            dbContext.Destinations.Update(destination);
            await dbContext.SaveChangesAsync();
        }

        public async Task DeleteDestinationAsync(int id)
        {
            var destination = await dbContext.Destinations.FindAsync(id);
            if (destination != null)
            {
                destination.IsDeleted = true;
                await dbContext.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Destination>> GetUserFavoritesAsync(string userId)
        {
            return await dbContext.UsersDestinations
                .Where(ud => ud.UserId == userId && !ud.Destination.IsDeleted)
                .Include(ud => ud.Destination)
                    .ThenInclude(d => d.Region)
                .Include(ud => ud.Destination)
                    .ThenInclude(d => d.Category)
                .Select(ud => ud.Destination)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task AddToFavoritesAsync(string userId, int destinationId)
        {
            var exists = await dbContext.UsersDestinations
                .AnyAsync(ud => ud.UserId == userId && ud.DestinationId == destinationId);

            if (!exists)
            {
                var userDestination = new UserDestination
                {
                    UserId = userId,
                    DestinationId = destinationId
                };

                await dbContext.UsersDestinations.AddAsync(userDestination);
                await dbContext.SaveChangesAsync();
            }
        }

        public async Task RemoveFromFavoritesAsync(string userId, int destinationId)
        {
            var userDestination = await dbContext.UsersDestinations
                .FirstOrDefaultAsync(ud => ud.UserId == userId && ud.DestinationId == destinationId);

            if (userDestination != null)
            {
                dbContext.UsersDestinations.Remove(userDestination);
                await dbContext.SaveChangesAsync();
            }
        }

        public async Task AddPhotoAsync(int destinationId, string imageUrl, string? caption)
        {
            var photo = new DestinationPhoto
            {
                DestinationId = destinationId,
                ImageUrl = imageUrl.Trim(),
                Caption = string.IsNullOrWhiteSpace(caption) ? null : caption.Trim(),
                UploadedOn = DateTime.Now
            };

            await dbContext.DestinationPhotos.AddAsync(photo);
            await dbContext.SaveChangesAsync();
        }

        public async Task<DestinationPhoto?> GetPhotoByIdAsync(int photoId)
        {
            return await dbContext.DestinationPhotos.FindAsync(photoId);
        }

        public async Task DeletePhotoAsync(int photoId)
        {
            var photo = await dbContext.DestinationPhotos.FindAsync(photoId);
            if (photo != null)
            {
                dbContext.DestinationPhotos.Remove(photo);
                await dbContext.SaveChangesAsync();
            }
        }

        public async Task MarkAsVisitedAsync(string userId, int destinationId, string? note)
        {
            var existingVisit = await dbContext.DestinationVisits
                .FirstOrDefaultAsync(v => v.UserId == userId && v.DestinationId == destinationId);

            if (existingVisit == null)
            {
                var visit = new DestinationVisit
                {
                    UserId = userId,
                    DestinationId = destinationId,
                    VisitedOn = DateTime.Now,
                    Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim()
                };

                await dbContext.DestinationVisits.AddAsync(visit);
            }
            else
            {
                existingVisit.VisitedOn = DateTime.Now;
                existingVisit.Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
            }

            await dbContext.SaveChangesAsync();
        }

        public async Task<IEnumerable<DestinationVisit>> GetUserVisitsAsync(string userId)
        {
            return await dbContext.DestinationVisits
                .Where(v => v.UserId == userId && !v.Destination.IsDeleted)
                .Include(v => v.Destination)
                    .ThenInclude(d => d.Region)
                .Include(v => v.Destination)
                    .ThenInclude(d => d.Category)
                .OrderByDescending(v => v.VisitedOn)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Album?> GetAlbumByIdAsync(int albumId)
        {
            return await dbContext.Albums
                .Include(a => a.Destination)
                .Include(a => a.Photos)
                .FirstOrDefaultAsync(a => a.Id == albumId);
        }

        public async Task<int> CreateAlbumAsync(int destinationId, string title, string? description)
        {
            var album = new Album
            {
                DestinationId = destinationId,
                Title = title.Trim(),
                Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim(),
                CreatedOn = DateTime.Now
            };

            await dbContext.Albums.AddAsync(album);
            await dbContext.SaveChangesAsync();
            return album.Id;
        }

        public async Task AddPhotosToAlbumAsync(int albumId, int destinationId, IEnumerable<string> imageUrls)
        {
            var validUrls = imageUrls
                .Where(u => !string.IsNullOrWhiteSpace(u))
                .Select(u => u.Trim())
                .Distinct()
                .ToList();

            foreach (var url in validUrls)
            {
                await dbContext.DestinationPhotos.AddAsync(new DestinationPhoto
                {
                    DestinationId = destinationId,
                    AlbumId = albumId,
                    ImageUrl = url,
                    UploadedOn = DateTime.Now
                });
            }

            if (validUrls.Any())
            {
                await dbContext.SaveChangesAsync();
            }
        }

        public async Task DeleteAlbumAsync(int albumId)
        {
            var album = await dbContext.Albums
                .Include(a => a.Photos)
                .FirstOrDefaultAsync(a => a.Id == albumId);

            if (album != null)
            {
                if (album.Photos.Any())
                {
                    dbContext.DestinationPhotos.RemoveRange(album.Photos);
                }

                dbContext.Albums.Remove(album);
                await dbContext.SaveChangesAsync();
            }
        }

    }
}
