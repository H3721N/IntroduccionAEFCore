using AutoMapper;
using IntroduccionAEFCore.Controllers.DTOs;
using IntroduccionAEFCore.Entities;
using IntroduccionAEFCore.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace IntroduccionAEFCore.Services
{
    public class RepositorioSeries : IRepositorioSeries
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public RepositorioSeries(ApplicationDbContext context, IMapper mapper){
            _context = context;
            _mapper = mapper;
        }

        public async Task Crear(Series dto)
        {

            var series = _mapper.Map<Series>(dto);

            if (series.Nombre.Length > 150)
            {
                throw new Exception("No se aceptan nombres de ma de 150 caracteres");
            }

            await _context.Series.AddAsync(series);
            await _context.SaveChangesAsync();

        }

        public async Task<List<Series>> Leer()
        {
            return await _context.Series.ToListAsync();
        }

        public async Task<Series> LeerPorId(Guid id)
        {
            return await _context.Series.FindAsync(id);
        }

        public async Task Actualizar(Series series)
        {
            _context.Series.Update(series);
            await _context.SaveChangesAsync();
        }

        public async Task Eliminar (Guid id)
        {
            var serie = await _context.Series.FindAsync(id);

            if (serie != null)
            {
                _context.Series.Remove(serie);
                await _context.SaveChangesAsync();
            }
        }
    }
}
