using GamerCR.Api.Models;

namespace GamerCR.Api.Data
{
    public static class VideojuegoData
    {
        public static List<Videojuego> Videojuegos = new()
        {
            new Videojuego
            {
                Id = 1,
                Nombre = "FIFA 25",
                Categoria = "Deportes",
                Precio = 45000
            },
            new Videojuego
            {
                Id = 2,
                Nombre = "God of War",
                Categoria = "Aventura",
                Precio = 60000
            }
        };
    }
}