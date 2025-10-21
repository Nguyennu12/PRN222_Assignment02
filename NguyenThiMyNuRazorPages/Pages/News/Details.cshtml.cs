using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;

namespace NguyenThiMyNuRazorPages.Pages.News
{
    public class DetailsModel : PageModel
    {
        private readonly INewsArticleRepository _newsRepo;
        public NewsArticle NewsArticle { get; set; }

        public DetailsModel(INewsArticleRepository newsRepo)
        {
            _newsRepo = newsRepo;
        }

        public IActionResult OnGet(string id)
        {
            if (string.IsNullOrEmpty(id))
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
    }
}