using System;
using System.Collections.Generic;
using System.Text;
using IntroduccionAEFCore.Entities;
using IntroduccionAEFCore.Migrations;

namespace IntroduccionAEFCore.Interfaces
{
    public interface IRepositorioClientes
    {
        Task Crear(Clientes dto);
        Task<List<Clientes>> LeerClientes();
        Task<Clientes> LeerPorId(Guid id);
        Task Actualizar(Clientes cliente);
        Task Eliminar(Guid id);
    }
}
