using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BibliotecaScolii.Data;
using BibliotecaScolii.Models;

namespace BibliotecaScolii.Pages.Carti;

public class IndexModel : PageModel
{
    private readonly BibliotecaContext _context;

    public IndexModel(BibliotecaContext context)
    {
        _context = context;
    }

    public IList<Carte> Carte { get; set; } = default!;
    public string TitluSort { get; set; } = string.Empty;
    public string MaterieSort { get; set; } = string.Empty;
    public string ClasaSort { get; set; } = string.Empty;
    public string DisponibilitateSort { get; set; } = string.Empty;
    public string CurrentFilter { get; set; } = string.Empty;
    public string CurrentSort { get; set; } = string.Empty;
    public string FiltruMaterie { get; set; } = string.Empty;
    public string FiltruDisponibilitate { get; set; } = string.Empty;
    public List<string> MateriiDisponibile { get; set; } = new();

    public async Task OnGetAsync(string sortOrder, string searchString, string filtruMaterie, string filtruDisponibilitate)
    {
        CurrentSort = sortOrder;
        TitluSort = String.IsNullOrEmpty(sortOrder) ? "titlu_desc" : "";
        MaterieSort = sortOrder == "materie" ? "materie_desc" : "materie";
        ClasaSort = sortOrder == "clasa" ? "clasa_desc" : "clasa";
        DisponibilitateSort = sortOrder == "disponibilitate" ? "disponibilitate_desc" : "disponibilitate";

        CurrentFilter = searchString ?? string.Empty;
        FiltruMaterie = filtruMaterie ?? string.Empty;
        FiltruDisponibilitate = filtruDisponibilitate ?? string.Empty;

        MateriiDisponibile = await _context.Carti
            .Select(c => c.Materie)
            .Distinct()
            .OrderBy(m => m)
            .ToListAsync();

        IQueryable<Carte> cartiQuery = _context.Carti.AsNoTracking();

        if (!String.IsNullOrEmpty(searchString))
        {
            cartiQuery = cartiQuery.Where(s =>
                s.Titlu.Contains(searchString) ||
                s.Autor.Contains(searchString));
        }

        if (!String.IsNullOrEmpty(filtruMaterie))
        {
            cartiQuery = cartiQuery.Where(s => s.Materie == filtruMaterie);
        }

        if (!String.IsNullOrEmpty(filtruDisponibilitate))
        {
            if (filtruDisponibilitate == "disponibil")
            {
                cartiQuery = cartiQuery.Where(s => s.EsteDisponibil == true);
            }
            else if (filtruDisponibilitate == "indisponibil")
            {
                cartiQuery = cartiQuery.Where(s => s.EsteDisponibil == false);
            }
        }

        cartiQuery = sortOrder switch
        {
            "titlu_desc" => cartiQuery.OrderByDescending(c => c.Titlu),
            "materie" => cartiQuery.OrderBy(c => c.Materie),
            "materie_desc" => cartiQuery.OrderByDescending(c => c.Materie),
            "clasa" => cartiQuery.OrderBy(c => c.Clasa),
            "clasa_desc" => cartiQuery.OrderByDescending(c => c.Clasa),
            "disponibilitate" => cartiQuery.OrderBy(c => c.EsteDisponibil),
            "disponibilitate_desc" => cartiQuery.OrderByDescending(c => c.EsteDisponibil),
            _ => cartiQuery.OrderBy(c => c.Titlu)
        };

        Carte = await cartiQuery.ToListAsync();
    }
}
