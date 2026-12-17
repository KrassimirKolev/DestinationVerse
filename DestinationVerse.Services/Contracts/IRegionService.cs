using DestinationVerse.Data.Entities;

namespace DestinationVerse.Services.Contracts
{
    public interface IRegionService
    {
        Task<IEnumerable<Region>> GetAllRegionsAsync();
        Task<bool> CreateRegionAsync(string name);
        Task<Region?> GetRegionByIdAsync(int id);
        Task<bool> UpdateRegionAsync(int id, string name);
        Task<bool> DeleteRegionAsync(int id);
    }
}
