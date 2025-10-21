using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;
using System.Text.Json;

namespace NguyenThiMyNuRazorPages.Pages.News
{
    public class IndexModel : PageModel
    {
        private readonly INewsArticleRepository _newsRepo;
        public List<NewsArticle> NewsArticles { get; set; }
        public SystemAccount CurrentUser { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SearchTerm { get; set; }

        public IndexModel(INewsArticleRepository newsRepo)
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

            CurrentUser = JsonSerializer.Deserialize<SystemAccount>(userJson);

            
            var articlesToFilter = string.IsNullOrEmpty(SearchTerm)
                ? _newsRepo.GetNewsArticles()
                : _newsRepo.Search(SearchTerm);
          
            if (CurrentUser.AccountRole == 2) // Lecturer
            {
                NewsArticles = articlesToFilter.Where(a => a.NewsStatus == true).ToList();
            }
            else // Admin & Staff
            {
                NewsArticles = articlesToFilter;
            }

            return Page();
        }

        // This handler must also respect the SearchTerm
        public PartialViewResult OnGetNewsTablePartial()
        {
            var userJson = HttpContext.Session.GetString("User");
            var user = JsonSerializer.Deserialize<SystemAccount>(userJson);

           
            var articlesToFilter = string.IsNullOrEmpty(SearchTerm)
                ? _newsRepo.GetNewsArticles()
                : _newsRepo.Search(SearchTerm);
            

            var articlesToShow = new List<NewsArticle>();

            if (user?.AccountRole == 2)
            {
                articlesToShow = articlesToFilter.Where(a => a.NewsStatus == true).ToList();
            }
            else
            {
                articlesToShow = articlesToFilter;
            }

            var model = new IndexModel(_newsRepo)
            {
                NewsArticles = articlesToShow,
                CurrentUser = user
            };

            return Partial("_NewsArticleTablePartial", model);
        }
    }
}