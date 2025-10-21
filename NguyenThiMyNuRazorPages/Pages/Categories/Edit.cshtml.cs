using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;

namespace NguyenThiMyNuRazorPages.Pages.Categories
{
    public class EditModel : PageModel
    {
        private readonly ICategoryRepository _categoryRepo;

        [BindProperty]
        public Category Category { get; set; }

        public EditModel(ICategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        public IActionResult OnGet(short id)
        {
            Category = _categoryRepo.GetCategoryById(id);
            if (Category == null)
            {
                return NotFound();
            }
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            _categoryRepo.UpdateCategory(Category);
            return RedirectToPage("./Index");
        }
    }
}