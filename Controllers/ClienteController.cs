using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TiendaProductos.WebAPI.Controllers.DTOs;
using IntroduccionAEFCore.Interfaces;
using IntroduccionAEFCore.Entities;

namespace TiendaProductos.WebAPI.Controllers;

[ApiController]
[Route("api/cliente/")]
public class ClienteController : ControllerBase
{

    private readonly IRepositorioClientes _service;

    public ClienteController(IRepositorioClientes service)
    {
        _service = service;
    }


    [HttpPost]
    public async Task<IActionResult> Post(ClienteDTO dto)
    {
        var cliente = new Clientes
        {
            Nombre = dto.Nombre,
            Genero = dto.Genero
        };
        //var cliente = _mapper.Map<Clientes>(dto);
        await _service.Crear(cliente);
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        return Ok(await _service.LeerClientes());
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> Get(Guid id)
    {
        var cliente = await _service.LeerPorId(id);
        if (cliente == null)
        {
            return NotFound();
        }
        return Ok(cliente);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(Guid id, ClienteDTO dto)
    {
        var cliente = new Clientes
        {
            Id = id,
            Nombre = dto.Nombre,
            Genero = dto.Genero
        };
        await _service.Actualizar(cliente);
        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.Eliminar(id);
        return Ok();
    }

}
