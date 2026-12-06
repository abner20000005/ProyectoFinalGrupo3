using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProyectoFinalGrupo3.Data;
using ProyectoFinalGrupo3.DTO;

namespace ProyectoFinalGrupo3.Repositories
{
    public class ReporteRepository : IReporteRepository
    {
        private readonly IDbContextFactory<AlquilerDbContext> _contextFactory;

        public ReporteRepository(IDbContextFactory<AlquilerDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<ReportePeriodoDto> ObtenerReportePeriodoAsync(
            DateTime fechaDesde,
            DateTime fechaHasta,
            string? estadoFiltro = null,
            CancellationToken cancellationToken = default)
        {
            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

            DateTime inicio = fechaDesde.Date;
            DateTime finExclusivo = fechaHasta.Date.AddDays(1);

            var query = context.Alquileres
                .AsNoTracking()
                .Include(a => a.Cliente)
                .Include(a => a.Detalles)
                    .ThenInclude(d => d.Equipo)
                .Where(a => a.FechaEntrega >= inicio && a.FechaEntrega < finExclusivo);

            if (!string.IsNullOrWhiteSpace(estadoFiltro) &&
                !estadoFiltro.Equals("Todos", StringComparison.OrdinalIgnoreCase))
            {
                if (estadoFiltro.Equals("Con Retraso", StringComparison.OrdinalIgnoreCase))
                {
                    DateTime hoy = DateTime.Today;
                    query = query.Where(a =>
                        a.FechaDevolucionPrevista < hoy &&
                        a.Detalles.Any(d => d.Cantidad > d.CantidadDevuelta));
                }
                else
                {
                    query = query.Where(a => a.Estado == estadoFiltro);
                }
            }

            var alquileresEntidades = await query
                .OrderByDescending(a => a.FechaEntrega)
                .ToListAsync(cancellationToken);

            var items = alquileresEntidades.Select(a =>
            {
                int diasFacturables = Math.Max(
                    1,
                    (a.FechaDevolucionPrevista.Date - a.FechaEntrega.Date).Days);

                var lineas = a.Detalles.Select(d => new LineaAlquilerReporteDto
                {
                    EquipoCodigo = d.Equipo?.Codigo ?? $"EQ-{d.EquipoId}",
                    EquipoNombre = d.Equipo?.Nombre ?? $"Equipo #{d.EquipoId}",
                    Cantidad = d.Cantidad,
                    CantidadDevuelta = d.CantidadDevuelta,
                    TarifaDiaria = d.TarifaDiaria,
                    Subtotal = d.Subtotal > 0m
                        ? d.Subtotal
                        : Math.Round(d.Cantidad * d.TarifaDiaria * diasFacturables, 2, MidpointRounding.AwayFromZero)
                }).ToList();

                decimal totalAlquiler = a.Total > 0m
                    ? a.Total
                    : lineas.Sum(l => l.Subtotal);

                return new AlquilerReporteItemDto
                {
                    AlquilerId = a.Id,
                    ClienteNombre = a.Cliente?.Nombre ?? $"Cliente #{a.ClienteId}",
                    FechaEntrega = a.FechaEntrega,
                    FechaDevolucionPrevista = a.FechaDevolucionPrevista,
                    DiasFacturables = diasFacturables,
                    Total = totalAlquiler,
                    Estado = a.Estado,
                    Lineas = lineas
                };
            }).ToList();

            return new ReportePeriodoDto
            {
                FechaDesde = fechaDesde.Date,
                FechaHasta = fechaHasta.Date,
                CantidadAlquileres = items.Count,
                TotalFacturado = items.Sum(x => x.Total),
                Alquileres = items
            };
        }
    }
}