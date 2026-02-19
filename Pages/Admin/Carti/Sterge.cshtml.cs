using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BibliotecaScolii.Data;
using BibliotecaScolii.Models;

namespace BibliotecaScolii.Pages.Admin.Carti;

public class StergeModel : PageModel
{
    private readonly BibliotecaContext _context;

    public StergeModel(BibliotecaContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Carte Carte { get; set; } = new();

    public string? Eroare { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (HttpContext.Session.GetString("IsAdmin") != "true")
        {
            return RedirectToPage("/Admin/Login");
        }

        var carte = await _context.Carti.FindAsync(id);
        if (carte == null)
        {
            return RedirectToPage("Index");
        }

        Carte = carte;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (HttpContext.Session.GetString("IsAdmin") != "true")
        {
            return RedirectToPage("/Admin/Login");
        }

        var carte = await _context.Carti.FindAsync(Carte.Id);
        if (carte == null)
        {
            return RedirectToPage("Index");
        }

        if (!carte.EsteDisponibil)
        {
            Eroare = "Nu puteti sterge aceasta carte deoarece este imprumutata in acest moment.";
            Carte = carte;
            return Page();
        }

        _context.Carti.Remove(carte);
        await _context.SaveChangesAsync();

        return RedirectToPage("Index");
    }
}
