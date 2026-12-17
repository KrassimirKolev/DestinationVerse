using DestinationVerse.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DestinationVerse.Controllers
{
    [Authorize]
    public class RegionController : Controller
    {
        private readonly IRegionService regionService;

        public RegionController(IRegionService regionService)
        {
            this.regionService = regionService;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View("CreateRegion");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string name)
        {
            bool isSuccess = await regionService.CreateRegionAsync(name);
            if (!isSuccess)
            {
                ModelState.AddModelError("Name", "Невалидно име или регионът вече съществува (между 3 и 20 символа).");
                return View("CreateRegion");
            }

            TempData["SuccessMessage"] = "Регионът беше добавен успешно.";
            return RedirectToAction("Create", "Destination");
        }

        [HttpGet]
        [Authorize(Roles = "Administrator")]
        public async Task<IActionResult> Edit(int id)
        {
            var region = await regionService.GetRegionByIdAsync(id);
            if (region == null)
            {
                return NotFound();
            }

            ViewBag.RegionId = id;
            return View("EditRegion", region.Name);
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, string name)
        {
            bool isSuccess = await regionService.UpdateRegionAsync(id, name);
            if (!isSuccess)
            {
                ModelState.AddModelError("Name", "Невалидно име на регион (между 3 и 20 символа).");
                ViewBag.RegionId = id;
                return View("EditRegion", name);
            }

            TempData["SuccessMessage"] = "Регионът е променен успешно.";
            return RedirectToAction("Create", "Destination");
        }

        [HttpPost]
        [Authorize(Roles = "Administrator")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            bool isDeleted = await regionService.DeleteRegionAsync(id);
            if (!isDeleted)
            {
                TempData["ErrorMessage"] = "Регионът не може да бъде изтрит, защото към него има активни дестинации!";
            }
            else
            {
                TempData["SuccessMessage"] = "Регионът е премахнат успешно от системата.";
            }

            return RedirectToAction("Create", "Destination");
        }
    }
}
