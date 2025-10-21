using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using NguyenThiMyNuRazorPages.Hubs;
using Repository.Interfaces;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;

namespace NguyenThiMyNuRazorPages.Pages.News
{
    public class CreateModel : PageModel
    {
        private readonly INewsArticleRepository _newsRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly ITagRepository _tagRepo;
        private readonly IHubContext<NewsHub> _hubContext;

        [BindProperty]
        public NewsArticle NewsArticle { get; set; } = new();
        [BindProperty]
        public List<int> SelectedTagIds { get; set; } = new();

        public SelectList Categories { get; set; }
        public List<Tag> AllTags { get; set; }

        public CreateModel(INewsArticleRepository newsRepo, ICategoryRepository categoryRepo, ITagRepository tagRepo, IHubContext<NewsHub> hubContext)
        {
            _newsRepo = newsRepo;
            _categoryRepo = categoryRepo;
            _tagRepo = tagRepo;
            _hubContext = hubContext;
        }

        public IActionResult OnGet()
        {
            Categories = new SelectList(_categoryRepo.GetCategories(), "CategoryID", "CategoryName");
            AllTags = _tagRepo.GetAllTags();
            return Partial("_CreateOrEditPartial", this);
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
            {
                Categories = new SelectList(_categoryRepo.GetCategories(), "CategoryID", "CategoryName");
                AllTags = _tagRepo.GetAllTags();
                return Partial("_CreateOrEditPartial", this);
            }

            var userJson = HttpContext.Session.GetString("User");
            var user = JsonSerializer.Deserialize<SystemAccount>(userJson);

            NewsArticle.CreatedByID = user.AccountID;
            NewsArticle.CreatedDate = DateTime.Now;
            NewsArticle.ModifiedDate = DateTime.Now;

          
            if (SelectedTagIds != null)
            {
                NewsArticle.NewsTags = SelectedTagIds.Select(tagId => new NewsTag { TagID = tagId }).ToList();
            }

            _newsRepo.SaveArticle(NewsArticle);

            await _hubContext.Clients.All.SendAsync("ReceiveNewsUpdate");
            return new JsonResult(new { success = true });
        }
    }
}