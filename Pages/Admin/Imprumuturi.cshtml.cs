using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BibliotecaScolii.Data;
using BibliotecaScolii.Models;

namespace BibliotecaScolii.Pages.Admin;

public class ImprumuturiModel : PageModel
{
    private readonly BibliotecaContext _context;

    public ImprumuturiModel(BibliotecaContext context)
    {
        _context = context;
    }

    public IList<Imprumut> Imprumuturi { get; set; } = default!;
    public string? Mesaj { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        if (HttpContext.Session.GetString("IsAdmin") != "true")
        {
            return RedirectToPage("/Admin/Login");
        }

        Imprumuturi = await _context.Imprumuturi
            .Include(i => i.Carte)
            .AsNoTracking()
            .OrderBy(i => i.DataImprumut)
            .ToListAsync();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int imprumutId)
    {
        if (HttpContext.Session.GetString("IsAdmin") != "true")
        {
            return RedirectToPage("/Admin/Login");
        }

        var imprumut = await _context.Imprumuturi
            .Include(i => i.Carte)
            .FirstOrDefaultAsync(i => i.Id == imprumutId);

        if (imprumut != null)
        {
            imprumut.Carte.EsteDisponibil = true;
            _context.Imprumuturi.Remove(imprumut);
            await _context.SaveChangesAsync();
            Mesaj = "Cartea a fost returnata cu succes!";
        }

        Imprumuturi = await _context.Imprumuturi
            .Include(i => i.Carte)
            .AsNoTracking()
            .OrderBy(i => i.DataImprumut)
            .ToListAsync();

        return Page();
    }
}
