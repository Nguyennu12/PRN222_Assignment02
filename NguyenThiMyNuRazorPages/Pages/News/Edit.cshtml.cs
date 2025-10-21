using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using NguyenThiMyNuRazorPages.Hubs;
using Repository.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace NguyenThiMyNuRazorPages.Pages.News
{
    public class EditModel : PageModel
    {
        private readonly INewsArticleRepository _newsRepo;
        private readonly ICategoryRepository _categoryRepo;
        private readonly ITagRepository _tagRepo;
        private readonly IHubContext<NewsHub> _hubContext;

        [BindProperty]
        public NewsArticle NewsArticle { get; set; }
        [BindProperty]
        public List<int> SelectedTagIds { get; set; }

        public SelectList Categories { get; set; }
        public List<Tag> AllTags { get; set; }

        public EditModel(INewsArticleRepository newsRepo, ICategoryRepository categoryRepo, ITagRepository tagRepo, IHubContext<NewsHub> hubContext)
        {
            _newsRepo = newsRepo;
            _categoryRepo = categoryRepo;
            _tagRepo = tagRepo;
            _hubContext = hubContext;
        }

        public IActionResult OnGet(string id)
        {
            NewsArticle = _newsRepo.GetNewsArticleById(id);
            if (NewsArticle == null) return NotFound();

            Categories = new SelectList(_categoryRepo.GetCategories(), "CategoryID", "CategoryName", NewsArticle.CategoryID);
            AllTags = _tagRepo.GetAllTags();
           
            SelectedTagIds = NewsArticle.NewsTags.Select(nt => nt.TagID).ToList();

            return Partial("_CreateOrEditPartial", this);
        }

        public async Task<IActionResult> OnPost()
        {
            if (!ModelState.IsValid)
            {
                Categories = new SelectList(_categoryRepo.GetCategories(), "CategoryID", "CategoryName", NewsArticle.CategoryID);
                AllTags = _tagRepo.GetAllTags();
                return Partial("_CreateOrEditPartial", this);
            }

            
            NewsArticle.NewsTags = SelectedTagIds?.Select(tagId => new NewsTag { NewsArticleID = NewsArticle.NewsArticleID, TagID = tagId }).ToList() ?? new List<NewsTag>();

            _newsRepo.UpdateArticle(NewsArticle);

            await _hubContext.Clients.All.SendAsync("ReceiveNewsUpdate");
            return new JsonResult(new { success = true });
        }
    }
}