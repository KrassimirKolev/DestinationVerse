using DestinationVerse.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DestinationVerse.Controllers
{
    [Authorize(Roles = "Administrator")]
    public class CategoryController : Controller
    {
        private readonly IDestinationService destinationService;

        public CategoryController(IDestinationService destinationService)
        {
            this.destinationService = destinationService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var categories = await destinationService.GetAllCategoriesAsync();
            return View(categories);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string name)
        {
            bool isSuccess = await destinationService.CreateCategoryAsync(name);
            if (!isSuccess)
            {
                TempData["ErrorMessage"] = "Невалидно име или категорията вече съществува (между 3 и 30 символа).";
            }
            else
            {
                TempData["SuccessMessage"] = "Категорията беше добавена успешно.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string name)
        {
            bool isSuccess = await destinationService.UpdateCategoryAsync(id, name);
            if (!isSuccess)
            {
                TempData["ErrorMessage"] = "Невалидно име на категория (между 3 и 30 символа).";
            }
            else
            {
                TempData["SuccessMessage"] = "Категорията беше обновена успешно.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await destinationService.DeleteCategoryAsync(id);
            if (!isDeleted)
            {
                TempData["ErrorMessage"] = "Категорията не може да бъде изтрита, защото към нея има активни дестинации!";
            }
            else
            {
                TempData["SuccessMessage"] = "Категорията беше премахната успешно.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
