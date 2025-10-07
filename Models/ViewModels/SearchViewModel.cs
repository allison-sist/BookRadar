using System.ComponentModel.DataAnnotations;
using BookRadar.Models;

namespace BookRadar.Models.ViewModels
{
    public class SearchViewModel
    {
        [Required(ErrorMessage = "Ingresa un autor")]
        [MinLength(2, ErrorMessage = "Debe tener al menos 2 caracteres")]
        public string Autor { get; set; } = string.Empty;

        public List<BookResult> Resultados { get; set; } = new();
        public string? Mensaje { get; set; }
        public bool Cargando { get; set; } = false;

        public int TotalResultados => Resultados?.Count ?? 0;
    }
}
