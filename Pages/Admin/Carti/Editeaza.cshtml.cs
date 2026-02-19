using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using BibliotecaScolii.Data;
using BibliotecaScolii.Models;

namespace BibliotecaScolii.Pages.Admin.Carti;

public class EditeazaModel : PageModel
{
    private readonly BibliotecaContext _context;

    public EditeazaModel(BibliotecaContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Carte Carte { get; set; } = new();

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

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var carteExistenta = await _context.Carti.FindAsync(Carte.Id);
        if (carteExistenta == null)
        {
            return RedirectToPage("Index");
        }

        carteExistenta.Titlu = Carte.Titlu;
        carteExistenta.Autor = Carte.Autor;
        carteExistenta.Materie = Carte.Materie;
        carteExistenta.Clasa = Carte.Clasa;

        await _context.SaveChangesAsync();

        return RedirectToPage("Index");
    }
}
