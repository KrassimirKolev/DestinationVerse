using DestinationVerse.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace DestinationVerse.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Administrator")]
    public class AdminController : Controller
    {
        private readonly IDestinationService destinationService;
        private readonly IRegionService regionService;

        public AdminController(
            IDestinationService destinationService,
            IRegionService regionService)
        {
            this.destinationService = destinationService;
            this.regionService = regionService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var destinations = await destinationService.GetAllAvailableDestinationsAsync();
            var regions = await regionService.GetAllRegionsAsync();
            var categories = await destinationService.GetAllCategoriesAsync();

            ViewBag.DestinationsCount = destinations.Count();
            ViewBag.RegionsCount = regions.Count();
            ViewBag.CategoriesCount = categories.Count();

            return View(destinations);
        }
    }
}
