using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookRadar.Migrations
{
    // Baseline: la tabla ya existe por script SQL (02-create-table-HistorialBusquedas.sql)
    public partial class Inicial : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Sin operaciones aquí porque el esquema lo creaste con SQL.
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Sin rollback en baseline.
        }
    }
}
