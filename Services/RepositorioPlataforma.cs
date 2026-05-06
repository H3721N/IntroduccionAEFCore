using AutoMapper;
using IntroduccionAEFCore.Entities;
using IntroduccionAEFCore.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace IntroduccionAEFCore.Services
{
    public class RepositorioPlataforma : IRepositorioPlataforma
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public RepositorioPlataforma (ApplicationDbContext context, IMapper mapper) {

            _context = context;
            _mapper = mapper;

        }

        public async Task Crear(Plataforma dto)
        {

            var plataforma = _mapper.Map<Plataforma>(dto);

            if (!dto.Nombre.All(char.IsLetter)) 
            {
                throw new Exception("El nombre solo permite letras");
            }

            if(plataforma.NumClientes < 0)
            {
                throw new Exception("El numero de clientes no puede ser negativo");
            }

            if (plataforma.Nombre.Length > 150)
            {
                throw new Exception("El nombre no puede tener más de 150 caracteres");
            }

            await _context.Plataformas.AddAsync(plataforma);
            await _context.SaveChangesAsync();

        }

        public async Task<List<Plataforma>> LeerPlataformas()
        {

            return await _context.Plataformas.ToListAsync();

        }

        public async Task<Plataforma> LeerPorId(Guid Id)
        {
            return await _context.Plataformas.FindAsync(Id);
        }

        public async Task Actualizar(Plataforma plataforma)
        {
            _context.Plataformas.Update(plataforma);
            await _context.SaveChangesAsync();
        }

        public async Task Eliminar(Guid id)
        {
            var plataforma = await _context.Plataformas.FindAsync(id);

            if (plataforma != null)
            {
                _context.Plataformas.Remove(plataforma);
                await _context.SaveChangesAsync();
            }
        }
    }
}
