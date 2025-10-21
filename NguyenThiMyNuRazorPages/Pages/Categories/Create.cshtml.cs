using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;
using System.Text.Json;

namespace NguyenThiMyNuRazorPages.Pages.Categories
{
    public class CreateModel : PageModel
    {
        private readonly ICategoryRepository _categoryRepo;

        [BindProperty]
        public Category Category { get; set; } = new();

        public CreateModel(ICategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        public IActionResult OnGet()
        {
           
            var userJson = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(userJson)) return RedirectToPage("/Login");

            var user = JsonSerializer.Deserialize<SystemAccount>(userJson);
            if (user?.AccountRole != 1) return Forbid();

            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _categoryRepo.AddCategory(Category);
            return RedirectToPage("./Index");
        }
    }
}