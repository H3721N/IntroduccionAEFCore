using IntroduccionAEFCore.Controllers.DTOs;
using IntroduccionAEFCore.Entities;
using IntroduccionAEFCore.Interfaces;
using IntroduccionAEFCore.Migrations;
using Microsoft.AspNetCore.Mvc;

namespace IntroduccionAEFCore.Controllers
{
    [ApiController]
    [Route("api/series")]
    public class SeriesController : ControllerBase
    {
        public readonly IRepositorioSeries _services;
        public SeriesController(IRepositorioSeries services)
        {
            _services = services;
        }

        [HttpPost]
        public async Task<IActionResult> Post(SeriesDTO dto)
        {
            var serie = new Series
            {
                Nombre = dto.Nombre,
            };

            try
            {
                await _services.Crear(serie);

                return Ok();

            } catch (Exception ex)
            {
                return BadRequest(new { mensaje = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _services.Leer());
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {
            var serie = await _services.LeerPorId(id);

            if (serie == null)
            {
                return NotFound();
            }

            return Ok(serie);
        }

        [HttpPut]
        [Route("{id}")]
        public async Task<IActionResult> Put(Guid id ,SeriesDTO dto)
        {
            var serie = new Series
            {
                Id = id,
                Nombre = dto.Nombre,
            };

            await _services.Actualizar(serie);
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
