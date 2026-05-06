using IntroduccionAEFCore.Controllers.DTOs;
using IntroduccionAEFCore.Entities;
using IntroduccionAEFCore.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace IntroduccionAEFCore.Controllers
{
    [ApiController]
    [Route("api/plataforma")]
    public class PlataformaController : ControllerBase
    {

        public readonly IRepositorioPlataforma _services;

        public PlataformaController(IRepositorioPlataforma services) { 
            _services = services;
        }

        [HttpPost]
        public async Task<IActionResult> Post(PlataformaDTO dto)
        {

            var plataforma = new Plataforma
            {
                Nombre = dto.Nombre,
                NumClientes = dto.NumClientes
            };

            try
            {

                await _services.Crear(plataforma);

                return Ok();

            }
            catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }

        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _services.LeerPlataformas());
        }

        [HttpGet]
        [Route("{Id}")]
        public async Task<IActionResult> Get(Guid Id)
        {
            var plataforma = await _services.LeerPorId(Id);

            if (plataforma == null)
            {
                return NotFound();
            }

            return Ok(plataforma);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Put(Guid id, PlataformaDTO dto)
        {
            var plataforma = new Plataforma
            {
                Id = id,
                Nombre = dto.Nombre,
                NumClientes = dto.NumClientes
            };

            await _services.Actualizar(plataforma);
            return Ok();
        }

        [HttpDelete]
        [Route("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _services.Eliminar(id);
            return Ok();
        }

    }
}
