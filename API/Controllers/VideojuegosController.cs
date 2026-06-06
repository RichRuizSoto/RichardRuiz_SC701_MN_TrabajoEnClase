using GamerCR.Api.Data;
using GamerCR.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace GamerCR.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideojuegosController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(VideojuegoData.Videojuegos);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var juego = VideojuegoData.Videojuegos
                .FirstOrDefault(x => x.Id == id);

            if (juego == null)
                return NotFound();

            return Ok(juego);
        }

        [HttpPost]
        public IActionResult Create(Videojuego juego)
        {
            juego.Id = VideojuegoData.Videojuegos.Max(x => x.Id) + 1;

            VideojuegoData.Videojuegos.Add(juego);

            return CreatedAtAction(
                nameof(GetById),
                new { id = juego.Id },
                juego);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Videojuego videojuego)
        {
            var juego = VideojuegoData.Videojuegos
                .FirstOrDefault(x => x.Id == id);

            if (juego == null)
                return NotFound();

            juego.Nombre = videojuego.Nombre;
            juego.Categoria = videojuego.Categoria;
            juego.Precio = videojuego.Precio;

            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var juego = VideojuegoData.Videojuegos
                .FirstOrDefault(x => x.Id == id);

            if (juego == null)
                return NotFound();

            VideojuegoData.Videojuegos.Remove(juego);

            return NoContent();
        }
    }
}