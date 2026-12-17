using DestinationVerse.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace DestinationVerse.Controllers
{
    [Authorize]
    public class GuideController : Controller
    {
        private readonly IDestinationService destinationService;

        public GuideController(IDestinationService destinationService)
        {
            this.destinationService = destinationService;
        }

        [HttpGet]
        public async Task<IActionResult> MyGuide()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                            ?? throw new InvalidOperationException("Потребителят не е намерен.");

            var favorites = await destinationService.GetUserFavoritesAsync(userId);
            return View(favorites);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddToGuide(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                            ?? throw new InvalidOperationException("Потребителят не е намерен.");

            await destinationService.AddToFavoritesAsync(userId, id);
            TempData["SuccessMessage"] = "Дестинацията беше добавена в личния Ви пътеводител.";
            return RedirectToAction(nameof(MyGuide));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RemoveFromGuide(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                            ?? throw new InvalidOperationException("Потребителят не е намерен.");

            await destinationService.RemoveFromFavoritesAsync(userId, id);
            TempData["SuccessMessage"] = "Дестинацията беше премахната от пътеводителя.";
            return RedirectToAction(nameof(MyGuide));
        }
    }
}
