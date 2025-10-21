using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;

namespace NguyenThiMyNuRazorPages.Pages.News
{
    public class DeleteModel : PageModel
    {
        private readonly INewsArticleRepository _newsRepo;

        [BindProperty]
        public NewsArticle NewsArticle { get; set; }

        public DeleteModel(INewsArticleRepository newsRepo)
        {
            _newsRepo = newsRepo;
        }

        public IActionResult OnGet(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            NewsArticle = _newsRepo.GetNewsArticleById(id);

            if (NewsArticle == null)
            {
                return NotFound();
            }
            return Page();
        }

        public IActionResult OnPost(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            _newsRepo.DeleteArticle(id);

            return RedirectToPage("./Index");
        }
    }
}