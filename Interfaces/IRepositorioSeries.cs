using IntroduccionAEFCore.Controllers.DTOs;
using IntroduccionAEFCore.Entities;

namespace IntroduccionAEFCore.Interfaces
{
    public interface IRepositorioSeries
    {
        Task Crear(Series dto);
        Task<List<Series>> Leer();
        Task<Series> LeerPorId(Guid id);
        Task Actualizar(Series series);
        Task Eliminar(Guid id);
    }
}
