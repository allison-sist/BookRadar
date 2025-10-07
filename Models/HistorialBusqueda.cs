using System.ComponentModel.DataAnnotations;

namespace BookRadar.Models
{
    public class HistorialBusqueda
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Autor { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string Titulo { get; set; } = string.Empty;

        public int? AnioPublicacion { get; set; }

        [MaxLength(200)]
        public string? Editorial { get; set; }

        // El script SQL define default SYSUTCDATETIME(); aquí lo seteamos desde el controlador
        public DateTime FechaConsulta { get; set; }
    }
}
