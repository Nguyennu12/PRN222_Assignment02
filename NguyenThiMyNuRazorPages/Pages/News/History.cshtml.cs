using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;
using System.Text.Json;

namespace NguyenThiMyNuRazorPages.Pages.News
{
    public class HistoryModel : PageModel
    {
        private readonly INewsArticleRepository _newsRepo;
        public List<NewsArticle> NewsHistory { get; set; }

        public HistoryModel(INewsArticleRepository newsRepo)
        {
            _newsRepo = newsRepo;
        }

        public IActionResult OnGet()
        {
            var userJson = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(userJson))
            {
                return RedirectToPage("/Login");
            }

            var user = JsonSerializer.Deserialize<SystemAccount>(userJson);
            var allArticles = _newsRepo.GetNewsArticles();

            
            NewsHistory = allArticles.Where(a => a.CreatedByID == user.AccountID).ToList();

            return Page();
        }
    }
}