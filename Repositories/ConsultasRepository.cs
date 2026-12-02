using System;
using System.Collections.Generic;
using System.Text;


using Microsoft.EntityFrameworkCore;
using ProyectoFinalGrupo3.Data;
using ProyectoFinalGrupo3.DTO;

namespace ProyectoFinalGrupo3.Repositories
{
    public class ConsultasRepository : IConsultasRepository
    {
        private readonly IDbContextFactory<AlquilerDbContext> _factory;

        public ConsultasRepository(IDbContextFactory<AlquilerDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<List<AlquilerConsultaDto>> ObtenerAlquileresAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Alquileres
                .Include(x => x.Cliente)
                .AsNoTracking()
                .Select(x => new AlquilerConsultaDto
                {
                    Id = x.Id,
                    Cliente = x.Cliente.Nombre,
                    FechaEntrega = x.FechaEntrega,
                    FechaDevolucionPrevista = x.FechaDevolucionPrevista,
                    Total = x.Total,
                    Estado = x.Estado
                })
                .ToListAsync();
        }

        public async Task<List<DisponibilidadEquipoDto>> ObtenerDisponibilidadAsync()
        {
            await using var db = await _factory.CreateDbContextAsync();

            return await db.Equipos
                .Include(x => x.Categoria)
                .AsNoTracking()
                .Select(x => new DisponibilidadEquipoDto
                {
                    Codigo = x.Codigo,
                    Equipo = x.Nombre,
                    Categoria = x.Categoria.Nombre,
                    CantidadTotal = x.CantidadTotal,
                    CantidadDisponible = x.CantidadDisponible,
                    Activo = x.Activo
                })
                .ToListAsync();
        }
    }
}
