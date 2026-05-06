using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using IntroduccionAEFCore.Entities;

using IntroduccionAEFCore.Interfaces;
using IntroduccionAEFCore;
using Microsoft.EntityFrameworkCore;
using TiendaProductos.WebAPI.Controllers.DTOs;


namespace IntroduccionAEFCore.Services;

public class RepositorioCliente : IRepositorioClientes
{
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;

    public RepositorioCliente(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task Crear(Clientes dto)
    {
        var cliente = _mapper.Map<Clientes>(dto);

        await _context.Clientes.AddAsync(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task<List<Clientes>> LeerClientes()
    {
        return await _context.Clientes.ToListAsync();
    }

    public async Task<Clientes> LeerPorId(Guid id)
    {
        return await _context.Clientes.FindAsync(id);
    }

    public async Task Actualizar(Clientes cliente)
    {
        _context.Clientes.Update(cliente);
        await _context.SaveChangesAsync();
    }
    public async Task Eliminar(Guid id)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if (cliente != null)
        {
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
        }
    }
}

