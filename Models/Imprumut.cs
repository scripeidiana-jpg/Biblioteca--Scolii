using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BibliotecaScolii.Models;

public class Imprumut
{
    public int Id { get; set; }

    [Required]
    public int CarteId { get; set; }

    [ForeignKey("CarteId")]
    public Carte Carte { get; set; } = null!;

    [Required(ErrorMessage = "Numele este obligatoriu.")]
    [RegularExpression(@"^[A-Z]+[a-zA-Z\s-]*$", ErrorMessage = "Numele trebuie sa inceapa cu majuscula (ex. Popescu)")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Numele trebuie sa aiba intre 2 si 50 de caractere.")]
    [Display(Name = "Nume")]
    public string NumeElev { get; set; } = string.Empty;

    [Required(ErrorMessage = "Prenumele este obligatoriu.")]
    [RegularExpression(@"^[A-Z]+[a-zA-Z\s-]*$", ErrorMessage = "Prenumele trebuie sa inceapa cu majuscula (ex. Ion sau Ana Maria)")]
    [StringLength(50, MinimumLength = 2, ErrorMessage = "Prenumele trebuie sa aiba intre 2 si 50 de caractere.")]
    [Display(Name = "Prenume")]
    public string PrenumeElev { get; set; } = string.Empty;

    [Required(ErrorMessage = "Clasa este obligatorie.")]
    [Range(1, 8, ErrorMessage = "Clasa trebuie sa fie intre 1 si 8.")]
    [Display(Name = "Clasa")]
    public int ClasaElev { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data imprumutului")]
    public DateTime DataImprumut { get; set; } = DateTime.Now;
}
