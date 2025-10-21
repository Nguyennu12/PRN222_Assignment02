using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;

namespace NguyenThiMyNuRazorPages.Pages.Accounts
{
    public class DeleteModel : PageModel
    {
        private readonly ISystemAccountRepository _accountRepo;

        [BindProperty]
        public SystemAccount Account { get; set; }

        public DeleteModel(ISystemAccountRepository accountRepo)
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
            _accountRepo.DeleteAccount(Account.AccountID);
            return RedirectToPage("./Index");
        }
    }
}