using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;
using System.Text.Json;

namespace NguyenThiMyNuRazorPages.Pages.Accounts
{
    public class IndexModel : PageModel
    {
        private readonly ISystemAccountRepository _accountRepo;
        public List<SystemAccount> Accounts { get; set; }

        public IndexModel(ISystemAccountRepository accountRepo)
        {
            _accountRepo = accountRepo;
        }

        public IActionResult OnGet()
        {
            
            var userJson = HttpContext.Session.GetString("User");
            if (string.IsNullOrEmpty(userJson))
            {
                return RedirectToPage("/Login");
            }
            var user = JsonSerializer.Deserialize<SystemAccount>(userJson);
            if (user?.AccountRole != 0) // Only Admin can access
            {
                return Forbid(); 
            }

           
            Accounts = _accountRepo.GetAccounts();
            return Page();
        }
    }
}