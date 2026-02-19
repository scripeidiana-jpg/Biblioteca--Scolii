using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BibliotecaScolii.Data;
using BibliotecaScolii.Models;

namespace BibliotecaScolii.Pages.Admin.Carti;

public class IndexModel : PageModel
{
    private readonly BibliotecaContext _context;

    public IndexModel(BibliotecaContext context)
    {
        _context = context;
    }

    public IList<Carte> Carti { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync()
    {
        if (HttpContext.Session.GetString("IsAdmin") != "true")
        {
            return RedirectToPage("/Admin/Login");
        }

        Carti = await _context.Carti
            .AsNoTracking()
            .OrderBy(c => c.Titlu)
            .ToListAsync();
        return Page();
    }
}
