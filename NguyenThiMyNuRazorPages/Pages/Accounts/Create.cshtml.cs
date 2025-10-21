using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;

namespace NguyenThiMyNuRazorPages.Pages.Accounts
{
    public class CreateModel : PageModel
    {
        private readonly ISystemAccountRepository _accountRepo;

        [BindProperty]
        public SystemAccount Account { get; set; } = new();

        public CreateModel(ISystemAccountRepository accountRepo)
        {
            _accountRepo = accountRepo;
        }

        public IActionResult OnGet()
        {
           
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _accountRepo.AddAccount(Account);

            return RedirectToPage("./Index");
        }
    }
}