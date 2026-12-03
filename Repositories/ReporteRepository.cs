using System;
using System.Collections.Generic;
using System.Text;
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

        public async Task<ReportePeriodoDto> ObtenerAlquileresPorPeriodoAsync(
            DateTime fechaDesde,
            DateTime fechaHasta,
            CancellationToken cancellationToken = default)
        {
            DateTime inicio = fechaDesde.Date;
            DateTime finExclusivo = fechaHasta.Date.AddDays(1);

            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

            var alquileres = await context.Alquileres
                .AsNoTracking()
                .Where(a => a.FechaEntrega >= inicio && a.FechaEntrega < finExclusivo)
                .OrderByDescending(a => a.FechaEntrega)
                .Select(a => new AlquilerReporteItemDto
                {
                    AlquilerId = a.Id,
                    ClienteNombre = a.Cliente.Nombre,
                    FechaEntrega = a.FechaEntrega,
                    FechaDevolucionPrevista = a.FechaDevolucionPrevista,
                    DiasFacturables = a.DiasFacturables,
                    Total = a.Total,
                    Estado = a.Estado,
                    Lineas = a.Detalles.Select(d => new LineaAlquilerReporteDto
                    {
                        EquipoCodigo = d.Equipo.Codigo,
                        EquipoNombre = d.Equipo.Nombre,
                        Cantidad = d.Cantidad,
                        CantidadDevuelta = d.CantidadDevuelta,
                        TarifaDiaria = d.TarifaDiaria,
                        Subtotal = d.Subtotal
                    }).ToList()
                })
                .ToListAsync(cancellationToken);

            decimal totalFacturado = alquileres.Sum(a => a.Total);

            return new ReportePeriodoDto
            {
                FechaDesde = inicio,
                FechaHasta = fechaHasta.Date,
                CantidadAlquileres = alquileres.Count,
                TotalFacturado = totalFacturado,
                Alquileres = alquileres
            };
        }
    }
}
