
using ProyectoFinalGrupo3.Data;
using ProyectoFinalGrupo3.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.Repositories
{
    public class EquipoRepository : IEquipoRepository
    {
        private readonly IDbContextFactory<AlquilerDbContext> _factory;

        public EquipoRepository(
            IDbContextFactory<AlquilerDbContext> factory)
            => _factory = factory;

        public async Task<List<Equipo>> ObtenerTodosAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            var equipos = await db.Equipos
                .Include(x => x.Categoria)
                .AsNoTracking()
                .ToListAsync();

            return equipos;
        }

        public async Task<Equipo?> ObtenerPorIdAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Equipos
                .Include(x => x.Categoria)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Equipo> AgregarAsync(Equipo equipo)
        {
            await using var db = await _factory.CreateDbContextAsync();

            db.Equipos.Add(equipo);
            await db.SaveChangesAsync();

            return equipo;
        }

        public async Task<bool> ActualizarAsync(Equipo equipo)
        {
            await using var db = await _factory.CreateDbContextAsync();

            var actual = await db.Equipos.FindAsync(equipo.Id);

            if (actual is null) return false;

            actual.Codigo = equipo.Codigo;
            actual.Nombre = equipo.Nombre;
            actual.CategoriaId = equipo.CategoriaId;
            actual.TarifaDiaria = equipo.TarifaDiaria;
            actual.CantidadTotal = equipo.CantidadTotal;
            actual.CantidadDisponible = equipo.CantidadDisponible;
            actual.Activo = equipo.Activo;

            await db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> DesactivarAsync(int id)
        {
            await using var db = await _factory.CreateDbContextAsync();

            var equipo = await db.Equipos.FindAsync(id);

            if (equipo is null) return false;

            equipo.Activo = false;

            await db.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ExisteCodigoAsync(
            string codigo, int? id = null)
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Equipos.AnyAsync(x =>
                x.Codigo == codigo &&
                (id == null || x.Id != id));
        }

        public async Task<List<Categoria>> ObtenerCategoriasAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Categorias
                .AsNoTracking()
                .OrderBy(x => x.Nombre)
                .ToListAsync();
        }
    }
}

