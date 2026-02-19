using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BibliotecaScolii.Data;
using BibliotecaScolii.Models;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaScolii.Pages.Carti;

public class ImprumutaModel : PageModel
{
    private readonly BibliotecaContext _context;

    public ImprumutaModel(BibliotecaContext context)
    {
        _context = context;
    }

    public Carte? Carte { get; set; }
    public string? Eroare { get; set; }

    [BindProperty]
    public int CarteId { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Numele este obligatoriu.")]
    public string NumeElev { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Prenumele este obligatoriu.")]
    public string PrenumeElev { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Clasa este obligatorie.")]
    [Range(1, 8, ErrorMessage = "Clasa trebuie sa fie intre 1 si 8.")]
    public int ClasaElev { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Carte = await _context.Carti.FindAsync(id);
        if (Carte == null || !Carte.EsteDisponibil)
        {
            return RedirectToPage("/Carti/Index");
        }
        CarteId = id;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Carte = await _context.Carti.FindAsync(CarteId);
        if (Carte == null)
        {
            return RedirectToPage("/Carti/Index");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (!Carte.EsteDisponibil)
        {
            Eroare = "Aceasta carte nu mai este disponibila.";
            return Page();
        }

        var areImprumut = await _context.Imprumuturi.AnyAsync(i =>
            i.NumeElev == NumeElev.Trim() &&
            i.PrenumeElev == PrenumeElev.Trim() &&
            i.ClasaElev == ClasaElev);

        if (areImprumut)
        {
            Eroare = "Aveti deja o carte imprumutata. Returnati cartea curenta inainte de a imprumuta alta.";
            return Page();
        }

        var imprumut = new Imprumut
        {
            CarteId = CarteId,
            NumeElev = NumeElev.Trim(),
            PrenumeElev = PrenumeElev.Trim(),
            ClasaElev = ClasaElev,
            DataImprumut = DateTime.Now
        };

        _context.Imprumuturi.Add(imprumut);
        Carte.EsteDisponibil = false;
        await _context.SaveChangesAsync();

        return RedirectToPage("/Carti/Index");
    }
}
