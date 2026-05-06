using IntroduccionAEFCore.Entidades;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IntroduccionAEFCore.Entities.Config
{
    public class GeneroConfig : IEntityTypeConfiguration<Genero>
    {
        public void Configure(EntityTypeBuilder<Genero> builder)
        {
            var cienciaFiccion = new Genero { Id = 5, Nombre = "Ciencia Ficcion" };
            var animacion = new Genero { Id = 6, Nombre = "animacion" };

            //builder.HasData(cienciaFiccion, animacion);

            builder.HasIndex(p => p.Nombre).IsUnique();
        }
    }
}
