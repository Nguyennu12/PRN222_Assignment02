using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;
using System.Text.Json;

namespace NguyenThiMyNuRazorPages.Pages.Profile
{
    public class IndexModel : PageModel
    {
        private readonly ISystemAccountRepository _accountRepo;

        [BindProperty]
        public SystemAccount CurrentUser { get; set; }

        [TempData]
        public string Message { get; set; }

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

            var userFromSession = JsonSerializer.Deserialize<SystemAccount>(userJson);

            
            if (userFromSession.AccountRole == 0) 
            {
                
                CurrentUser = userFromSession;
            }
            else 
            {
               
                CurrentUser = _accountRepo.GetAccountById(userFromSession.AccountID);
            }
            

            if (CurrentUser == null)
            {
                
                return NotFound("User not found.");
            }

            return Page();
        }

        public IActionResult OnPost()
        {
           
            if (CurrentUser.AccountRole == 0)
            {
                Message = "Admin profile cannot be changed from here.";
                return Page();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            _accountRepo.UpdateAccount(CurrentUser);
            HttpContext.Session.SetString("User", JsonSerializer.Serialize(CurrentUser));

            Message = "Your profile has been updated successfully!";
            return RedirectToPage();
        }
    }
}