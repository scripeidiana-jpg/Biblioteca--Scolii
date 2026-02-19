using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BibliotecaScolii.Data;
using BibliotecaScolii.Models;

namespace BibliotecaScolii.Pages.Carti;

public class DetaliiModel : PageModel
{
    private readonly BibliotecaContext _context;

    public DetaliiModel(BibliotecaContext context)
    {
        _context = context;
    }

    public Carte Carte { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var carte = await _context.Carti
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

        if (carte == null)
        {
            return NotFound();
        }

        Carte = carte;
        return Page();
    }
}
