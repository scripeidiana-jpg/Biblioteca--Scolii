using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BibliotecaScolii.Data;
using BibliotecaScolii.Models;

namespace BibliotecaScolii.Pages.Admin.Carti;

public class CreeazaModel : PageModel
{
    private readonly BibliotecaContext _context;

    public CreeazaModel(BibliotecaContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Carte Carte { get; set; } = new();

    public IActionResult OnGet()
    {
        if (HttpContext.Session.GetString("IsAdmin") != "true")
        {
            return RedirectToPage("/Admin/Login");
        }
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (HttpContext.Session.GetString("IsAdmin") != "true")
        {
            return RedirectToPage("/Admin/Login");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        Carte.EsteDisponibil = true;
        _context.Carti.Add(Carte);
        await _context.SaveChangesAsync();

        return RedirectToPage("Index");
    }
}
