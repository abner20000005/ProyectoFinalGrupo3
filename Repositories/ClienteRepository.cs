using System;
using System.Collections.Generic;
using System.Text;

using Microsoft.EntityFrameworkCore;
using ProyectoFinalGrupo3.Data;
using ProyectoFinalGrupo3.Models;

namespace ProyectoFinalGrupo3.Repositories
{
    public class ClienteRepository : IClienteRepository
    {
        private readonly IDbContextFactory<AlquilerDbContext> _factory;

        public ClienteRepository(IDbContextFactory<AlquilerDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<List<Cliente>> ObtenerTodosAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Clientes
                .AsNoTracking()
                .OrderBy(x => x.Nombre)
                .ToListAsync();
        }

        public async Task<Cliente?> ObtenerPorIdAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Clientes
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> ExisteIdentidadAsync(
            string identidad, int idExcluir = 0)
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Clientes.AnyAsync(
                x => x.Identidad == identidad && x.Id != idExcluir);
        }

        public async Task<Cliente> AgregarAsync(Cliente cliente)
        {
            await using var db = await _factory.CreateDbContextAsync();

            db.Clientes.Add(cliente);
            await db.SaveChangesAsync();

            return cliente;
        }

        public async Task<bool> ActualizarAsync(Cliente cliente)
        {
            await using var db = await _factory.CreateDbContextAsync();

            var actual = await db.Clientes.FindAsync(cliente.Id);

            if (actual == null)
                return false;

            actual.Nombre = cliente.Nombre;
            actual.Identidad = cliente.Identidad;
            actual.Telefono = cliente.Telefono;
            actual.Correo = cliente.Correo;
            actual.Activo = cliente.Activo;

            await db.SaveChangesAsync();

            return true;
        }
    }
}