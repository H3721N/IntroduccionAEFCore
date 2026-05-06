using IntroduccionAEFCore.Entities;

namespace IntroduccionAEFCore.Interfaces
{
    public interface IRepositorioPlataforma
    {
        Task Crear(Plataforma dto);
        Task<List<Plataforma>> LeerPlataformas();
        Task<Plataforma> LeerPorId(Guid id);
        Task Actualizar(Plataforma plataforma);
        Task Eliminar(Guid id);
    }
}
