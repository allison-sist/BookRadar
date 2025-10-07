using BookRadar.Models;
using Microsoft.EntityFrameworkCore;

namespace BookRadar.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> opts) : base(opts) { }

        public DbSet<HistorialBusqueda> HistorialBusquedas => Set<HistorialBusqueda>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HistorialBusqueda>(e =>
            {
                e.Property(p => p.Autor).HasMaxLength(200).IsRequired();
                e.Property(p => p.Titulo).HasMaxLength(500).IsRequired();
                e.Property(p => p.Editorial).HasMaxLength(200);
                // El default y el índice único ya los crea el script SQL (para no romper con migraciones).
            });
        }
    }
}
