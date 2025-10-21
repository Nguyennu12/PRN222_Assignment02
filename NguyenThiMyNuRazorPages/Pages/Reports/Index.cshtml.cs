using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;
using System.Text.Json;

namespace NguyenThiMyNuRazorPages.Pages.Reports
{
    public class IndexModel : PageModel
    {
        private readonly INewsArticleRepository _newsRepo;

        
        [BindProperty(SupportsGet = true)]
        public DateTime StartDate { get; set; } = DateTime.Today.AddDays(-7); 

        [BindProperty(SupportsGet = true)]
        public DateTime EndDate { get; set; } = DateTime.Today; 

        public List<NewsArticle> ReportResult { get; set; }

        public IndexModel(INewsArticleRepository newsRepo)
        {
            _newsRepo = newsRepo;
        }

        public IActionResult OnGet()
        {
            
            var userJson = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(userJson)) return RedirectToPage("/Login");
            var user = JsonSerializer.Deserialize<SystemAccount>(userJson);
            if (user?.AccountRole != 0) return Forbid();

            
            ReportResult = _newsRepo.GetNewsArticlesByPeriod(StartDate, EndDate);
            return Page();
        }

        public IActionResult OnPost()
        {
            
            ReportResult = _newsRepo.GetNewsArticlesByPeriod(StartDate, EndDate);
            return Page();
        }
    }
}