using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using BibliotecaScolii.Data;
using BibliotecaScolii.Models;
using System.ComponentModel.DataAnnotations;

namespace BibliotecaScolii.Pages.Carti;

public class ReturneazaModel : PageModel
{
    private readonly BibliotecaContext _context;

    public ReturneazaModel(BibliotecaContext context)
    {
        _context = context;
    }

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

    public Imprumut? ImprumutGasit { get; set; }
    public string? Mesaj { get; set; }
    public string? Eroare { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostCautaAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        ImprumutGasit = await _context.Imprumuturi
            .Include(i => i.Carte)
            .FirstOrDefaultAsync(i =>
                i.NumeElev == NumeElev.Trim() &&
                i.PrenumeElev == PrenumeElev.Trim() &&
                i.ClasaElev == ClasaElev);

        if (ImprumutGasit == null)
        {
            Eroare = "Nu a fost gasit niciun imprumut activ pentru datele introduse.";
        }

        return Page();
    }

    public async Task<IActionResult> OnPostReturneazaAsync(int imprumutId)
    {
        var imprumut = await _context.Imprumuturi
            .Include(i => i.Carte)
            .FirstOrDefaultAsync(i => i.Id == imprumutId);

        if (imprumut == null)
        {
            Eroare = "Imprumutul nu a fost gasit.";
            return Page();
        }

        imprumut.Carte.EsteDisponibil = true;
        _context.Imprumuturi.Remove(imprumut);
        await _context.SaveChangesAsync();

        Mesaj = "Cartea a fost returnata cu succes!";
        return Page();
    }
}
