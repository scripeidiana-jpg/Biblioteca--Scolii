using Microsoft.EntityFrameworkCore;
using BibliotecaScolii.Models;

namespace BibliotecaScolii.Data;

public class BibliotecaContext : DbContext
{
    public BibliotecaContext(DbContextOptions<BibliotecaContext> options) : base(options)
    {
    }

    public DbSet<Carte> Carti { get; set; }
    public DbSet<Imprumut> Imprumuturi { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Carte>().HasData(
            new Carte { Id = 1, Titlu = "Matematica pentru clasa a 5-a", Autor = "Ion Popescu", Materie = "Matematica", Clasa = 5, EsteDisponibil = true },
            new Carte { Id = 2, Titlu = "Limba Romana - Manual clasa a 6-a", Autor = "Maria Ionescu", Materie = "Limba Romana", Clasa = 6, EsteDisponibil = true },
            new Carte { Id = 3, Titlu = "Istorie - Epoca Moderna", Autor = "Andrei Vasile", Materie = "Istorie", Clasa = 7, EsteDisponibil = true },
            new Carte { Id = 4, Titlu = "Geografie - Romania", Autor = "Elena Dumitrescu", Materie = "Geografie", Clasa = 8, EsteDisponibil = true },
            new Carte { Id = 5, Titlu = "Fizica - Mecanica", Autor = "Dan Georgescu", Materie = "Fizica", Clasa = 7, EsteDisponibil = true },
            new Carte { Id = 6, Titlu = "Biologie - Corpul Uman", Autor = "Ana Stanescu", Materie = "Biologie", Clasa = 8, EsteDisponibil = true },
            new Carte { Id = 7, Titlu = "Chimie - Elemente si Compusi", Autor = "Mihai Radu", Materie = "Chimie", Clasa = 8, EsteDisponibil = true },
            new Carte { Id = 8, Titlu = "Matematica pentru clasa a 3-a", Autor = "Ion Popescu", Materie = "Matematica", Clasa = 3, EsteDisponibil = true },
            new Carte { Id = 9, Titlu = "Limba Romana - Lecturi clasa a 4-a", Autor = "Maria Ionescu", Materie = "Limba Romana", Clasa = 4, EsteDisponibil = true },
            new Carte { Id = 10, Titlu = "Educatie Civica", Autor = "Cristina Moldovan", Materie = "Educatie Civica", Clasa = 4, EsteDisponibil = true }
        );
    }
}
