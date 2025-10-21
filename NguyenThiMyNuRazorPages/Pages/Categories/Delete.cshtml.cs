using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;

namespace NguyenThiMyNuRazorPages.Pages.Categories
{
    public class DeleteModel : PageModel
    {
        private readonly ICategoryRepository _categoryRepo;
        private readonly INewsArticleRepository _newsRepo; 

        [BindProperty]
        public Category Category { get; set; }

        [TempData]
        public string ErrorMessage { get; set; }

        public DeleteModel(ICategoryRepository categoryRepo, INewsArticleRepository newsRepo)
        {
            _categoryRepo = categoryRepo;
            _newsRepo = newsRepo;
        }

        public IActionResult OnGet(short id)
        {
            Category = _categoryRepo.GetCategoryById(id);
            if (Category == null) return NotFound();
            return Page();
        }

        public IActionResult OnPost()
        {
            
            var articles = _newsRepo.GetNewsArticles();
            bool isCategoryInUse = articles.Any(a => a.CategoryID == Category.CategoryID);

            if (isCategoryInUse)
            {
                ErrorMessage = "Cannot delete this category because it is being used by one or more news articles.";
                return Page(); 
            }

            
            _categoryRepo.DeleteCategory(Category.CategoryID);
            return RedirectToPage("./Index");
        }
    }
}