using System.ComponentModel.DataAnnotations;

namespace IntroduccionAEFCore.Entidades
{
    public class Genero
    {
        public int Id { get; set; }

        [StringLength(maximumLength: 150)]
        public string Nombre { get; set; } = null!;
        public HashSet<Pelicula> Peliculas { get; set; } = new HashSet<Pelicula>();

    }
}
