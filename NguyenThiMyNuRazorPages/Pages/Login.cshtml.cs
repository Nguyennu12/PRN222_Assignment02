using BusinessObjects;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Repository.Interfaces;
using System.Text.Json;

public class LoginModel : PageModel
{
    private readonly ISystemAccountRepository _accountRepo;
    private readonly IConfiguration _configuration;

    [TempData]
    public string ErrorMessage { get; set; }

    public LoginModel(ISystemAccountRepository accountRepo, IConfiguration configuration)
    {
        _accountRepo = accountRepo;
        _configuration = configuration;
    }

    public void OnGet()
    {
    }

    public IActionResult OnPost(string email, string password)
    {
        // Check admin account information from appsettings.json
        var adminEmail = _configuration["AdminAccount:Email"];
        var adminPassword = _configuration["AdminAccount:Password"];

        if (email.Equals(adminEmail) && password.Equals(adminPassword))
        {
            var adminAccount = new SystemAccount
            {
                AccountEmail = adminEmail,
                AccountRole = 0 // Convention: 0 represents the Admin role
            };
            // Save admin information into Session
            HttpContext.Session.SetString("User", JsonSerializer.Serialize(adminAccount));
            return RedirectToPage("/News/Index");
        }

        // Check the account from the database
        var account = _accountRepo.GetAccount(email, password);

        if (account != null)
        {
            // Save user information into Session
            HttpContext.Session.SetString("User", JsonSerializer.Serialize(account));
            return RedirectToPage("/News/Index");
        }

        ErrorMessage = "Invalid email or password.";
        return Page();
    }
}
