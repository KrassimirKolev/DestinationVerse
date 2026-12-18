using DestinationVerse.Data.Entities;

namespace DestinationVerse.Services.Contracts
{
    public interface IDestinationService
    {
        Task<IEnumerable<Destination>> GetAllAvailableDestinationsAsync();

        Task<(IEnumerable<Destination> Destinations, int TotalCount)> GetFilteredDestinationsAsync(
            string? searchTerm,
            int? regionId,
            int? categoryId,
            int page,
            int pageSize);

        Task<IEnumerable<Destination>> GetTopRatedDestinationsAsync(int count = 3);

        Task<IEnumerable<Category>> GetAllCategoriesAsync();

        Task<Category?> GetCategoryByIdAsync(int id);

        Task<bool> CreateCategoryAsync(string name);

        Task<bool> UpdateCategoryAsync(int id, string name);

        Task<bool> DeleteCategoryAsync(int id);

        Task AddDestinationAsync(Destination destination);

        Task<Destination?> GetDestinationByIdAsync(int id);

        Task UpdateDestinationAsync(Destination destination);

        Task DeleteDestinationAsync(int id);

        Task<IEnumerable<Destination>> GetUserFavoritesAsync(string userId);

        Task AddToFavoritesAsync(string userId, int destinationId);

        Task RemoveFromFavoritesAsync(string userId, int destinationId);

        Task AddPhotoAsync(int destinationId, string imageUrl, string? caption);

        Task<DestinationPhoto?> GetPhotoByIdAsync(int photoId);

        Task DeletePhotoAsync(int photoId);

        Task MarkAsVisitedAsync(string userId, int destinationId, string? note);

        Task<IEnumerable<DestinationVisit>> GetUserVisitsAsync(string userId);

        Task<Album?> GetAlbumByIdAsync(int albumId);

        Task<int> CreateAlbumAsync(int destinationId, string title, string? description);

        Task AddPhotosToAlbumAsync(int albumId, int destinationId, IEnumerable<string> imageUrls);

        Task DeleteAlbumAsync(int albumId);
    }
}
