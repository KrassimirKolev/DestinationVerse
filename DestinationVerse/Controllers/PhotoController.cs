using DestinationVerse.Services.Contracts;
using DestinationVerse.ViewModels.Destination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace DestinationVerse.Controllers
{
    [Authorize]
    public class PhotoController : Controller
    {
        private readonly IDestinationService destinationService;

        public PhotoController(IDestinationService destinationService)
        {
            this.destinationService = destinationService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(PhotoFormModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Моля, въведете валиден URL адрес за снимката.";
                return RedirectToAction("Details", "Destination", new { id = model.DestinationId });
            }

            var destination = await destinationService.GetDestinationByIdAsync(model.DestinationId);
            if (destination == null)
            {
                return NotFound();
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            bool isAdmin = User.IsInRole("Administrator");

            if (destination.PublisherId != userId && !isAdmin)
            {
                TempData["ErrorMessage"] = "Само авторът на дестинацията или администратор може да добавя снимки в галерията.";
                return RedirectToAction("Details", "Destination", new { id = model.DestinationId });
            }

            await destinationService.AddPhotoAsync(model.DestinationId, model.ImageUrl, model.Caption);
            TempData["SuccessMessage"] = "Снимката беше добавена в галерията успешно.";
            return RedirectToAction("Details", "Destination", new { id = model.DestinationId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int destinationId)
        {
            var photo = await destinationService.GetPhotoByIdAsync(id);
            if (photo == null)
            {
                return NotFound();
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
                TempData["ErrorMessage"] = "Нямате права да изтриете тази снимка.";
                return RedirectToAction("Details", "Destination", new { id = destinationId });
            }

            await destinationService.DeletePhotoAsync(id);
            TempData["SuccessMessage"] = "Снимката беше премахната от галерията.";
            return RedirectToAction("Details", "Destination", new { id = destinationId });
        }
    }
}
