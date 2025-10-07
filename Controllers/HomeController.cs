using System.Net.Http.Json;
using BookRadar.Data;
using BookRadar.Models;
using BookRadar.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookRadar.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IHttpClientFactory _httpFactory;

        public HomeController(AppDbContext db, IHttpClientFactory httpFactory)
        {
            _db = db;
            _httpFactory = httpFactory;
        }

        [HttpGet]
        public IActionResult Index() => View(new SearchViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(SearchViewModel vm)
        {
            if (string.IsNullOrWhiteSpace(vm.Autor))
            {
                ModelState.AddModelError(nameof(vm.Autor), "Ingresa el nombre de un autor.");
                return View(vm);
            }

            // 1) Llamada a API: solo los campos necesarios
            var http = _httpFactory.CreateClient();
            string baseUrl = "https://openlibrary.org/search.json";
            string q = $"author={Uri.EscapeDataString(vm.Autor)}";
            string fields = "fields=title,first_publish_year,publish_year,publisher,publisher_facet";
            string limit = "limit=20";
            string url = $"{baseUrl}?{q}&{fields}&{limit}";

            OpenLibraryResponse? response;
            try
            {
                response = await http.GetFromJsonAsync<OpenLibraryResponse>(url);
            }
            catch
            {
                vm.Mensaje = "No se pudo contactar la API de Open Library. Intenta de nuevo.";
                return View(vm);
            }

            // 2) Mapear resultados
            vm.Resultados = response?.Docs?
                .Select(d =>
                {
                    int? year = d.FirstPublishYear ?? d.PublishYear?.Min();
                    string? publisher =
                        (d.Publisher is { Count: > 0 } ? d.Publisher[0] : null)
                        ?? (d.PublisherFacet is { Count: > 0 } ? d.PublisherFacet[0] : null);

                    return new BookResult
                    {
                        Title = d.Title ?? "(Sin título)",
                        FirstPublishYear = year,
                        Publisher = string.IsNullOrWhiteSpace(publisher) ? null : publisher
                    };
                })
                .Where(x => !string.IsNullOrWhiteSpace(x.Title))
                .Take(20)
                .ToList() ?? new();

            // 3) Limpiar historial viejo (opcional: >10 min)
            var cutoff = DateTime.UtcNow.AddMinutes(-10);
            await _db.HistorialBusquedas
                     .Where(h => h.FechaConsulta < cutoff)
                     .ExecuteDeleteAsync();

            // 4) Guardar con regla "no guardar si se hizo en < 1 minuto"
            var ahoraUtc = DateTime.UtcNow;
            var haceUnMinuto = ahoraUtc.AddMinutes(-1);

            foreach (var r in vm.Resultados)
            {
                bool existeReciente = await _db.HistorialBusquedas.AnyAsync(h =>
                    h.Autor == vm.Autor &&
                    h.Titulo == r.Title &&
                    h.FechaConsulta > haceUnMinuto);

                if (existeReciente)
                    continue;

                var existente = await _db.HistorialBusquedas
                    .FirstOrDefaultAsync(h => h.Autor == vm.Autor && h.Titulo == r.Title);

                if (existente is null)
                {
                    _db.HistorialBusquedas.Add(new HistorialBusqueda
                    {
                        Autor = vm.Autor,
                        Titulo = r.Title,
                        AnioPublicacion = r.FirstPublishYear,
                        Editorial = r.Publisher,
                        FechaConsulta = ahoraUtc
                    });
                }
                else
                {
                    existente.AnioPublicacion = r.FirstPublishYear;
                    existente.Editorial = r.Publisher;
                    existente.FechaConsulta = ahoraUtc;
                }
            }

            try
            {
                await _db.SaveChangesAsync();
            }
            catch
            {
                // Evita romper en demo si hubo una colisión con índice único (por script SQL)
            }

            return View(vm);
        }

        [HttpGet]
        public IActionResult Historial()
        {
            var cutoff = DateTime.UtcNow.AddMinutes(-10);
            var items = _db.HistorialBusquedas
                .Where(h => h.FechaConsulta >= cutoff)
                .OrderByDescending(h => h.FechaConsulta)
                .Take(200)
                .ToList();

            if (items.Count == 0)
            {
                ViewBag.Mensaje = "No hay historial disponible. Realiza una búsqueda primero.";
                return View("HistorialVacio");
            }

            return View(items);
        }

        public IActionResult Privacy() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LimpiarHistorial()
        {
            await _db.HistorialBusquedas.ExecuteDeleteAsync();
            return RedirectToAction(nameof(Historial));
        }
    }




}
