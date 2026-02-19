using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace BibliotecaScolii.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Carti",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Titlu = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Autor = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Materie = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Clasa = table.Column<int>(type: "INTEGER", nullable: false),
                    EsteDisponibil = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Carti", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Imprumuturi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    CarteId = table.Column<int>(type: "INTEGER", nullable: false),
                    NumeElev = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    PrenumeElev = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    ClasaElev = table.Column<int>(type: "INTEGER", nullable: false),
                    DataImprumut = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Imprumuturi", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Imprumuturi_Carti_CarteId",
                        column: x => x.CarteId,
                        principalTable: "Carti",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Carti",
                columns: new[] { "Id", "Autor", "Clasa", "EsteDisponibil", "Materie", "Titlu" },
                values: new object[,]
                {
                    { 1, "Ion Popescu", 5, true, "Matematica", "Matematica pentru clasa a 5-a" },
                    { 2, "Maria Ionescu", 6, true, "Limba Romana", "Limba Romana - Manual clasa a 6-a" },
                    { 3, "Andrei Vasile", 7, true, "Istorie", "Istorie - Epoca Moderna" },
                    { 4, "Elena Dumitrescu", 8, true, "Geografie", "Geografie - Romania" },
                    { 5, "Dan Georgescu", 7, true, "Fizica", "Fizica - Mecanica" },
                    { 6, "Ana Stanescu", 8, true, "Biologie", "Biologie - Corpul Uman" },
                    { 7, "Mihai Radu", 8, true, "Chimie", "Chimie - Elemente si Compusi" },
                    { 8, "Ion Popescu", 3, true, "Matematica", "Matematica pentru clasa a 3-a" },
                    { 9, "Maria Ionescu", 4, true, "Limba Romana", "Limba Romana - Lecturi clasa a 4-a" },
                    { 10, "Cristina Moldovan", 4, true, "Educatie Civica", "Educatie Civica" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Imprumuturi_CarteId",
                table: "Imprumuturi",
                column: "CarteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Imprumuturi");

            migrationBuilder.DropTable(
                name: "Carti");
        }
    }
}
