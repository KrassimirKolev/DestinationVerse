using DestinationVerse.Data.Entities;
using DestinationVerse.Services.Contracts;
using DestinationVerse.ViewModels.Destination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace DestinationVerse.Controllers
{
    [Authorize]
    public class DestinationController : Controller
    {
        private readonly IDestinationService destinationService;
        private readonly IRegionService regionService;
        private readonly ICommentService commentService;

        public DestinationController(
            IDestinationService destinationService,
            IRegionService regionService,
            ICommentService commentService)
        {
            this.destinationService = destinationService;
            this.regionService = regionService;
            this.commentService = commentService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var destinations = await destinationService.GetAllAvailableDestinationsAsync();
            return View(destinations);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var regions = await regionService.GetAllRegionsAsync();

            var model = new DestinationFormModel
            {
                Regions = regions.Select(r => new RegionSelectViewModel
                {
                    Id = r.Id,
                    Name = r.Name
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DestinationFormModel model)
        {
            if (!ModelState.IsValid)
            {
                var regions = await regionService.GetAllRegionsAsync();
                model.Regions = regions.Select(r => new RegionSelectViewModel
                {
                    Id = r.Id,
                    Name = r.Name
                }).ToList();

                return View(model);
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                            ?? throw new InvalidOperationException("Потребителят не е намерен.");

            var destination = new Destination
            {
                Title = model.Title,
                Description = model.Description,
                CoverImageUrl = model.CoverImageUrl,
                RegionId = model.RegionId,
                PublishedOn = DateTime.Now,
                PublisherId = userId,
                IsDeleted = false
            };

            await destinationService.AddDestinationAsync(destination);
            TempData["SuccessMessage"] = "Дестинацията беше добавена успешно.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var destination = await destinationService.GetDestinationByIdAsync(id);
            if (destination == null)
            {
                return NotFound();
            }

            ViewBag.Comments = await commentService.GetCommentsByDestinationIdAsync(id);
            ViewBag.AverageRating = await commentService.GetAverageRatingAsync(id);
            ViewBag.NewComment = new CommentFormModel { DestinationId = id };

            return View(destination);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var destination = await destinationService.GetDestinationByIdAsync(id);
            if (destination == null)
            {
                TempData["ErrorMessage"] = "Дестинацията не е намерена.";
                return RedirectToAction(nameof(Index));
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            if (destination.PublisherId != userId)
            {
                TempData["ErrorMessage"] = "Нямате права за редакция на чужда дестинация!";
                return RedirectToAction(nameof(Index));
            }

            var regions = await regionService.GetAllRegionsAsync();

            var model = new DestinationFormModel
            {
                Title = destination.Title,
                Description = destination.Description,
                CoverImageUrl = destination.CoverImageUrl,
                RegionId = destination.RegionId,
                Regions = regions.Select(r => new RegionSelectViewModel
                {
                    Id = r.Id,
                    Name = r.Name
                })
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DestinationFormModel model)
        {
            if (!ModelState.IsValid)
            {
                var regions = await regionService.GetAllRegionsAsync();
                model.Regions = regions.Select(r => new RegionSelectViewModel { Id = r.Id, Name = r.Name });
                return View(model);
            }

            var destination = await destinationService.GetDestinationByIdAsync(id);
            if (destination == null)
            {
                TempData["ErrorMessage"] = "Дестинацията не е намерена.";
                return RedirectToAction(nameof(Index));
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            if (destination.PublisherId != userId)
            {
                TempData["ErrorMessage"] = "Нямате права за модифициране на чужда дестинация!";
                return RedirectToAction(nameof(Index));
            }

            destination.Title = model.Title;
            destination.Description = model.Description;
            destination.CoverImageUrl = model.CoverImageUrl;
            destination.RegionId = model.RegionId;

            await destinationService.UpdateDestinationAsync(destination);
            TempData["SuccessMessage"] = "Дестинацията е обновена успешно.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var destination = await destinationService.GetDestinationByIdAsync(id);
            if (destination == null)
            {
                TempData["ErrorMessage"] = "Дестинацията не е намерена.";
                return RedirectToAction(nameof(Index));
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            if (destination.PublisherId != userId)
            {
                TempData["ErrorMessage"] = "Нямате права за изтриване на чужда дестинация!";
                return RedirectToAction(nameof(Index));
            }

            await destinationService.DeleteDestinationAsync(id);
            TempData["SuccessMessage"] = "Дестинацията е изтрита успешно.";
            return RedirectToAction(nameof(Index));
        }
    }
}
