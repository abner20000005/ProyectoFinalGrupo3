using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProyectoFinalGrupo3.Data;
using ProyectoFinalGrupo3.DTO;

namespace ProyectoFinalGrupo3.Repositories
{
    public class AlquilerReporteRepository : IAlquilerReporteRepository
    {
        private readonly IDbContextFactory<AlquilerDbContext> _contextFactory;

        public AlquilerReporteRepository(IDbContextFactory<AlquilerDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<ReportePeriodoDto> ObtenerReportePeriodoAsync(
            DateTime fechaDesde,
            DateTime fechaHasta,
            CancellationToken cancellationToken = default)
        {
            await using var db = await _contextFactory.CreateDbContextAsync(cancellationToken);

            DateTime inicio = fechaDesde.Date;
            DateTime finExclusivo = fechaHasta.Date.AddDays(1);

            var alquileres = await db.Alquileres
                .AsNoTracking()
                .Where(a => a.FechaEntrega >= inicio && a.FechaEntrega < finExclusivo)
                .OrderByDescending(a => a.FechaEntrega)
                .Select(a => new AlquilerReporteItemDto
                {
                    AlquilerId = a.Id,
                    ClienteNombre = a.Cliente != null ? a.Cliente.Nombre : $"Cliente #{a.ClienteId}",
                    FechaEntrega = a.FechaEntrega,
                    FechaDevolucionPrevista = a.FechaDevolucionPrevista,
                    DiasFacturables = Math.Max(1, EF.Functions.DateDiffDay(a.FechaEntrega, a.FechaDevolucionPrevista)),
                    Total = a.Total,
                    Estado = a.Estado,
                    Lineas = a.Detalles.Select(d => new LineaAlquilerReporteDto
                    {
                        EquipoCodigo = d.Equipo != null ? d.Equipo.Codigo : $"EQ-{d.EquipoId}",
                        EquipoNombre = d.Equipo != null ? d.Equipo.Nombre : $"Equipo #{d.EquipoId}",
                        Cantidad = d.Cantidad,
                        CantidadDevuelta = d.CantidadDevuelta,
                        TarifaDiaria = d.TarifaDiaria,
                        Subtotal = d.Subtotal
                    }).ToList()
                })
                .ToListAsync(cancellationToken);

            return new ReportePeriodoDto
            {
                FechaDesde = inicio,
                FechaHasta = fechaHasta.Date,
                CantidadAlquileres = alquileres.Count,
                TotalFacturado = alquileres.Sum(x => x.Total),
                Alquileres = alquileres
            };
        }

        public async Task<AlquilerReporteItemDto?> ObtenerAlquilerReporteAsync(
            int alquilerId,
            CancellationToken cancellationToken = default)
        {
            await using var db = await _contextFactory.CreateDbContextAsync(cancellationToken);

            return await db.Alquileres
                .AsNoTracking()
                .Where(a => a.Id == alquilerId)
                .Select(a => new AlquilerReporteItemDto
                {
                    AlquilerId = a.Id,
                    ClienteNombre = a.Cliente != null ? a.Cliente.Nombre : $"Cliente #{a.ClienteId}",
                    FechaEntrega = a.FechaEntrega,
                    FechaDevolucionPrevista = a.FechaDevolucionPrevista,
                    DiasFacturables = Math.Max(1, EF.Functions.DateDiffDay(a.FechaEntrega, a.FechaDevolucionPrevista)),
                    Total = a.Total,
                    Estado = a.Estado,
                    Lineas = a.Detalles.Select(d => new LineaAlquilerReporteDto
                    {
                        EquipoCodigo = d.Equipo != null ? d.Equipo.Codigo : $"EQ-{d.EquipoId}",
                        EquipoNombre = d.Equipo != null ? d.Equipo.Nombre : $"Equipo #{d.EquipoId}",
                        Cantidad = d.Cantidad,
                        CantidadDevuelta = d.CantidadDevuelta,
                        TarifaDiaria = d.TarifaDiaria,
                        Subtotal = d.Subtotal
                    }).ToList()
                })
                .SingleOrDefaultAsync(cancellationToken);
        }
    }
}