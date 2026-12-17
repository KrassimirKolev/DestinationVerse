using DestinationVerse.Data;
using DestinationVerse.Data.Entities;
using DestinationVerse.Services.Contracts;
using Microsoft.EntityFrameworkCore;

namespace DestinationVerse.Services
{
    public class RegionService : IRegionService
    {
        private readonly ApplicationDbContext dbContext;

        public RegionService(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Region>> GetAllRegionsAsync()
        {
            return await dbContext.Regions.AsNoTracking().ToListAsync();
        }

        public async Task<bool> CreateRegionAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 3 || name.Trim().Length > 20)
            {
                return false;
            }

            var cleanedName = name.Trim();
            var exists = await dbContext.Regions.AnyAsync(r => r.Name == cleanedName);
            if (exists)
            {
                return false;
            }

            var region = new Region
            {
                Name = cleanedName
            };

            await dbContext.Regions.AddAsync(region);
            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<Region?> GetRegionByIdAsync(int id)
        {
            return await dbContext.Regions.FindAsync(id);
        }

        public async Task<bool> UpdateRegionAsync(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length < 3 || name.Trim().Length > 20)
            {
                return false;
            }

            var region = await dbContext.Regions.FindAsync(id);
            if (region == null)
            {
                return false;
            }

            region.Name = name.Trim();
            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteRegionAsync(int id)
        {
            var region = await dbContext.Regions.FindAsync(id);
            if (region == null)
            {
                return false;
            }

            var hasActiveDestinations = await dbContext.Destinations
                .AnyAsync(d => d.RegionId == id && !d.IsDeleted);

            if (hasActiveDestinations)
            {
                return false;
            }

            dbContext.Regions.Remove(region);
            await dbContext.SaveChangesAsync();
            return true;
        }
    }
}
