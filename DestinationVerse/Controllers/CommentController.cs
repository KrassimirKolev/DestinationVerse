using DestinationVerse.Data.Entities;
using DestinationVerse.Services.Contracts;
using DestinationVerse.ViewModels.Destination;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;

namespace DestinationVerse.Controllers
{
    [Authorize]
    public class CommentController : Controller
    {
        private readonly ICommentService commentService;

        public CommentController(ICommentService commentService)
        {
            this.commentService = commentService;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(CommentFormModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Коментарът трябва да бъде между 4 и 500 символа, а оценката между 1 и 5.";
                return RedirectToAction("Details", "Destination", new { id = model.DestinationId });
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var comment = new Comment
            {
                Text = model.Text.Trim(),
                Rating = model.Rating,
                DestinationId = model.DestinationId,
                AuthorId = userId
            };

            await commentService.AddCommentAsync(comment);
            TempData["SuccessMessage"] = "Успешно добавихте коментар и оценка!";
            return RedirectToAction("Details", "Destination", new { id = model.DestinationId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, int destinationId)
        {
            var comment = await commentService.GetCommentByIdAsync(id);
            if (comment == null)
            {
                return NotFound();
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            bool isAdmin = User.IsInRole("Administrator");

            if (comment.AuthorId == userId || isAdmin)
            {
                await commentService.DeleteCommentAsync(id);
                TempData["SuccessMessage"] = "Коментарът беше изтрит.";
            }
            else
            {
                TempData["ErrorMessage"] = "Нямате права да изтриете този коментар!";
            }

            return RedirectToAction("Details", "Destination", new { id = destinationId });
        }
    }
}
