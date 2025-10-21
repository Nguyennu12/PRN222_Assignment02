using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;

namespace NguyenThiMyNuRazorPages.Pages.Accounts
{
    public class DetailsModel : PageModel
    {
        private readonly ISystemAccountRepository _accountRepo;

       
        public SystemAccount Account { get; set; }

        public DetailsModel(ISystemAccountRepository accountRepo)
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
    }
}