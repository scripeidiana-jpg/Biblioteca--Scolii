using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BibliotecaScolii.Pages.Admin;

public class LoginModel : PageModel
{
    private readonly IConfiguration _configuration;

    public LoginModel(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    [BindProperty]
    public string Parola { get; set; } = string.Empty;

    public string? Eroare { get; set; }

    public IActionResult OnGet()
    {
        if (HttpContext.Session.GetString("IsAdmin") == "true")
        {
            return RedirectToPage("/Admin/Carti/Index");
        }
        return Page();
    }

    public IActionResult OnPost()
    {
        var adminPassword = _configuration["AdminPassword"];

        if (Parola == adminPassword)
        {
            HttpContext.Session.SetString("IsAdmin", "true");
            return RedirectToPage("/Admin/Carti/Index");
        }

        Eroare = "Parola incorecta.";
        return Page();
    }
}
