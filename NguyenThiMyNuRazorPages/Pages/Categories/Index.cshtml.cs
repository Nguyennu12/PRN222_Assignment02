using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;
using System.Text.Json;

namespace NguyenThiMyNuRazorPages.Pages.Categories
{
    public class IndexModel : PageModel
    {
        private readonly ICategoryRepository _categoryRepo;
        public List<Category> Categories { get; set; }

        public IndexModel(ICategoryRepository categoryRepo)
        {
            _categoryRepo = categoryRepo;
        }

        public IActionResult OnGet()
        {
            var userJson = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(userJson)) return RedirectToPage("/Login");

            var user = JsonSerializer.Deserialize<SystemAccount>(userJson);
            if (user?.AccountRole != 1) return Forbid(); // Only staff can access

            Categories = _categoryRepo.GetCategories();
            return Page();
        }
    }
}