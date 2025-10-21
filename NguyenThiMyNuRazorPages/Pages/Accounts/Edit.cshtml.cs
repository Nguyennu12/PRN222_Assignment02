using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;

namespace NguyenThiMyNuRazorPages.Pages.Accounts
{
    public class EditModel : PageModel
    {
        private readonly ISystemAccountRepository _accountRepo;

        [BindProperty]
        public SystemAccount Account { get; set; }

        public EditModel(ISystemAccountRepository accountRepo)
        {
            _accountRepo = accountRepo;
        }

        public IActionResult OnGet(short id)
        {
            Account = _accountRepo.GetAccountById(id);
            if (Account == null)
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

            _accountRepo.UpdateAccount(Account);
            return RedirectToPage("./Index");
        }
    }
}