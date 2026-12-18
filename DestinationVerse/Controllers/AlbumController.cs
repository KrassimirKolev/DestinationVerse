using DestinationVerse.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace DestinationVerse.Controllers
{
    [Authorize]
    public class AlbumController : Controller
    {
        private readonly IDestinationService destinationService;

        public AlbumController(IDestinationService destinationService)
        {
            this.destinationService = destinationService;
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var album = await destinationService.GetAlbumByIdAsync(id);
            if (album == null)
            {
                return NotFound();
            }

            return View(album);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int destinationId, string title, string? description)
        {
            if (string.IsNullOrWhiteSpace(title) || title.Trim().Length < 3 || title.Trim().Length > 60)
            {
                TempData["ErrorMessage"] = "Заглавието на албума трябва да бъде между 3 и 60 символа.";
                return RedirectToAction("Details", "Destination", new { id = destinationId });
            }

            var destination = await destinationService.GetDestinationByIdAsync(destinationId);
            if (destination == null)
            {
                return NotFound();
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            bool isAdmin = User.IsInRole("Administrator");

            if (destination.PublisherId != userId && !isAdmin)
            {
                TempData["ErrorMessage"] = "Само авторът на дестинацията или администратор може да създава албуми.";
                return RedirectToAction("Details", "Destination", new { id = destinationId });
            }

            int albumId = await destinationService.CreateAlbumAsync(destinationId, title, description);
            TempData["SuccessMessage"] = "Албумът беше създаден успешно!";
            return RedirectToAction(nameof(Details), new { id = albumId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddPhotos(int albumId, string urlsText)
        {
            var album = await destinationService.GetAlbumByIdAsync(albumId);
            if (album == null)
            {
                return NotFound();
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            bool isAdmin = User.IsInRole("Administrator");

            if (album.Destination.PublisherId != userId && !isAdmin)
            {
                TempData["ErrorMessage"] = "Нямате права да добавяте снимки в този албум.";
                return RedirectToAction(nameof(Details), new { id = albumId });
            }

            if (string.IsNullOrWhiteSpace(urlsText))
            {
                TempData["ErrorMessage"] = "Моля, въведете поне един валиден URL адрес.";
                return RedirectToAction(nameof(Details), new { id = albumId });
            }

            var urls = urlsText
                .Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)
                .Where(u => Uri.TryCreate(u.Trim(), UriKind.Absolute, out _))
                .ToList();

            if (!urls.Any())
            {
                TempData["ErrorMessage"] = "Не бяха открити валидни URL адреси на снимки.";
                return RedirectToAction(nameof(Details), new { id = albumId });
            }

            await destinationService.AddPhotosToAlbumAsync(albumId, album.DestinationId, urls);
            TempData["SuccessMessage"] = $"Успешно добавихте {urls.Count} снимки в албума!";
            return RedirectToAction(nameof(Details), new { id = albumId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int destinationId)
        {
            var album = await destinationService.GetAlbumByIdAsync(id);
            if (album == null)
            {
                return NotFound();
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            bool isAdmin = User.IsInRole("Administrator");

            if (album.Destination.PublisherId != userId && !isAdmin)
            {
                TempData["ErrorMessage"] = "Нямате права да изтриете този албум.";
                return RedirectToAction("Details", "Destination", new { id = destinationId });
            }

            await destinationService.DeleteAlbumAsync(id);
            TempData["SuccessMessage"] = "Албумът беше изтрит успешно.";
            return RedirectToAction("Details", "Destination", new { id = destinationId });
        }
    }
}
