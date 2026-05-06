using AutoMapper;
using IntroduccionAEFCore.Controllers.DTOs;
using IntroduccionAEFCore.Entidades;
using IntroduccionAEFCore.Entities;
using TiendaProductos.WebAPI.Controllers.DTOs;

namespace IntroduccionAEFCore.Utilities
{
    public class AutoMapperProfiles: Profile
    {
        public AutoMapperProfiles()
        {
            CreateMap<GeneroCreacionDTO, Genero>();

            CreateMap<ActorCreacionDTO, Actor>();
            CreateMap<Actor, ActorDTO>();

            CreateMap<ComentarioCreacionDTO, Comentario>();

            CreateMap<PeliculasCreacionDTO, Pelicula>()
                .ForMember(ent => ent.Generos, dto =>
                    dto.MapFrom(campo => campo.Generos.Select(id => new Genero { Id = id })));
            CreateMap<PeliculaActorCreacionDTO, PeliculaActor>();

            // CLientes

            CreateMap<ClienteDTO, Clientes>();

            // Platadforma

            CreateMap<PlataformaDTO, Plataforma>();

            // Series

            CreateMap<SeriesDTO, Series>();
        }
    }
}
