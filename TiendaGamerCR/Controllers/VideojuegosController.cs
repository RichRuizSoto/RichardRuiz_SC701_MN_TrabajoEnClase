using GamerCR.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;

namespace GamerCR.Mvc.Controllers
{
    public class VideojuegosController : Controller
    {
        private readonly HttpClient _httpClient;

        public VideojuegosController(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient();

            _httpClient.BaseAddress =
                new Uri("https://localhost:7252/api/videojuegos/");
        }

        // LISTAR TODOS
        public async Task<IActionResult> Index()
        {
            var response = await _httpClient.GetAsync("");

            if (!response.IsSuccessStatusCode)
                return View(new List<Videojuego>());

            var json = await response.Content.ReadAsStringAsync();

            var juegos = JsonSerializer.Deserialize<List<Videojuego>>
            (
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            );

            return View(juegos);
        }

        // DETALLE
        public async Task<IActionResult> Details(int id)
        {
            var response = await _httpClient.GetAsync(id.ToString());

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();

            var juego = JsonSerializer.Deserialize<Videojuego>
            (
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            );

            return View(juego);
        }

        // CREATE GET
        public IActionResult Create()
        {
            return View();
        }

        // CREATE POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Videojuego videojuego)
        {
            if (!ModelState.IsValid)
                return View(videojuego);

            var content = new StringContent(
                JsonSerializer.Serialize(videojuego),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync("", content);

            if (!response.IsSuccessStatusCode)
                return View(videojuego);

            return RedirectToAction(nameof(Index));
        }

        // EDIT GET
        public async Task<IActionResult> Edit(int id)
        {
            var response = await _httpClient.GetAsync(id.ToString());

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();

            var juego = JsonSerializer.Deserialize<Videojuego>
            (
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            );

            return View(juego);
        }

        // EDIT POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Videojuego videojuego)
        {
            if (!ModelState.IsValid)
                return View(videojuego);

            var content = new StringContent(
                JsonSerializer.Serialize(videojuego),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PutAsync(
                videojuego.Id.ToString(),
                content);

            if (!response.IsSuccessStatusCode)
                return View(videojuego);

            return RedirectToAction(nameof(Index));
        }

        // DELETE GET
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetAsync(id.ToString());

            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();

            var juego = JsonSerializer.Deserialize<Videojuego>
            (
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                }
            );

            return View(juego);
        }

        // DELETE POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _httpClient.DeleteAsync(id.ToString());

            return RedirectToAction(nameof(Index));
        }
    }
}