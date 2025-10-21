using BusinessObjects;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace NguyenThiMyNuRazorPages.Pages
{
    public class IndexModel : PageModel
    {
        private readonly INewsArticleRepository _newsRepo;
        public List<NewsArticle> PublicNews { get; set; }

        public IndexModel(INewsArticleRepository newsRepo)
        {
            _newsRepo = newsRepo;
        }

        public void OnGet()
        {
            PublicNews = _newsRepo.GetNewsArticles()
                                  .Where(a => a.NewsStatus == true)
                                  .ToList();
        }
    }
}