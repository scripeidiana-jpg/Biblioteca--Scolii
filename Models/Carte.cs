using System.ComponentModel.DataAnnotations;

namespace BibliotecaScolii.Models;

public class Carte
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Titlul este obligatoriu.")]
    [StringLength(150, MinimumLength = 3, ErrorMessage = "Titlul trebuie sa aiba intre 3 si 150 de caractere.")]
    [Display(Name = "Titlu")]
    public string Titlu { get; set; } = string.Empty;

    [Required(ErrorMessage = "Autorul este obligatoriu.")]
    [RegularExpression(@"^[A-Z]+[a-zA-Z\s-]*$", ErrorMessage = "Numele autorului trebuie sa inceapa cu majuscula.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Numele autorului trebuie sa aiba intre 3 si 100 de caractere.")]
    [Display(Name = "Autor")]
    public string Autor { get; set; } = string.Empty;

    [Required(ErrorMessage = "Materia este obligatorie.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Materia trebuie sa aiba intre 3 si 50 de caractere.")]
    [Display(Name = "Materie")]
    public string Materie { get; set; } = string.Empty;

    [Required(ErrorMessage = "Clasa este obligatorie.")]
    [Range(1, 8, ErrorMessage = "Clasa trebuie sa fie intre 1 si 8.")]
    [Display(Name = "Clasa")]
    public int Clasa { get; set; }

    [Display(Name = "Disponibilitate")]
    public bool EsteDisponibil { get; set; } = true;
}
