using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProyectoFinalGrupo3.Data;
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Models;

namespace ProyectoFinalGrupo3.Repositories
{
    public class DevolucionRepository : IDevolucionRepository
    {
        private readonly IDbContextFactory<AlquilerDbContext> _contextFactory;

        public DevolucionRepository(IDbContextFactory<AlquilerDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<IReadOnlyList<Alquiler>> ObtenerAlquileresPendientesAsync(
            CancellationToken cancellationToken = default)
        {
            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

            return await context.Alquileres
                .AsNoTracking()
                .Include(a => a.Cliente)
                .Include(a => a.Detalles)
                    .ThenInclude(d => d.Equipo)
                .Where(a => a.Detalles.Any(d => d.Cantidad > d.CantidadDevuelta))
                .OrderByDescending(a => a.FechaEntrega)
                .ToListAsync(cancellationToken);
        }

        public async Task<ResultadoDevolucionDto> RegistrarDevolucionAtomicaAsync(
            RegistrarDevolucionDto solicitud,
            CancellationToken cancellationToken = default)
        {
            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            await using var transaction = await context.Database.BeginTransactionAsync(cancellationToken);

            var detalle = await context.AlquilerDetalles
                .Include(d => d.Alquiler)
                    .ThenInclude(a => a.Detalles)
                .Include(d => d.Equipo)
                .FirstOrDefaultAsync(d => d.Id == solicitud.AlquilerDetalleId, cancellationToken)
                ?? throw new InvalidOperationException("No se encontró el detalle del alquiler seleccionado.");

            int pendienteActual = detalle.Cantidad - detalle.CantidadDevuelta;

            if (solicitud.CantidadDevuelta <= 0)
                throw new InvalidOperationException("La cantidad devuelta debe ser un entero positivo.");

            if (solicitud.CantidadDevuelta > pendienteActual)
                throw new InvalidOperationException(
                    $"No se puede devolver más de lo pendiente ({pendienteActual} unidad(es) disponible(s) para devolver).");

            int diasRetraso = (solicitud.FechaDevolucion.Date - detalle.Alquiler.FechaDevolucionPrevista.Date).Days;
            if (diasRetraso < 0)
                diasRetraso = 0;

            int unidadesPendientesRestantes = pendienteActual - solicitud.CantidadDevuelta;
            decimal tarifaDiaria = detalle.TarifaDiaria;

            // 20% de la tarifa diaria por unidad pendiente por cada día entero de retraso
            decimal cargoRetraso = Math.Round(
                diasRetraso * unidadesPendientesRestantes * (tarifaDiaria * 0.20m),
                2,
                MidpointRounding.AwayFromZero);

            if (cargoRetraso < 0m)
                cargoRetraso = 0m;

            // Actualizar cantidades en AlquilerDetalle y stock disponible en Equipo
            detalle.CantidadDevuelta += solicitud.CantidadDevuelta;
            detalle.Equipo.CantidadDisponible += solicitud.CantidadDevuelta;

            var devolucionDetalle = new DevolucionDetalle
            {
                AlquilerDetalleId = detalle.Id,
                CantidadDevuelta = solicitud.CantidadDevuelta,
                DiasRetraso = diasRetraso,
                CargoRetraso = cargoRetraso,
                AlquilerDetalle = detalle
            };

            var devolucion = new Devolucion
            {
                AlquilerId = detalle.AlquilerId,
                FechaDevolucion = solicitud.FechaDevolucion,
                TotalCargoRetraso = cargoRetraso,
                Alquiler = detalle.Alquiler,
                Detalles = new List<DevolucionDetalle> { devolucionDetalle }
            };

            devolucionDetalle.Devolucion = devolucion;

            if (detalle.Alquiler.Detalles.All(x => x.CantidadDevuelta >= x.Cantidad))
            {
                detalle.Alquiler.Estado = "Cerrado";
            }

            context.Devoluciones.Add(devolucion);
            await context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            string desglose =
                $"{diasRetraso} día(s) de retraso × {unidadesPendientesRestantes} unidad(es) pendiente(s) × 20% de {tarifaDiaria:C2} = {cargoRetraso:C2}";

            return new ResultadoDevolucionDto
            {
                DevolucionId = devolucion.Id,
                AlquilerId = devolucion.AlquilerId,
                AlquilerDetalleId = detalle.Id,
                CantidadDevuelta = solicitud.CantidadDevuelta,
                CantidadPendienteRestante = unidadesPendientesRestantes,
                DiasRetraso = diasRetraso,
                CargoRetraso = cargoRetraso,
                TotalCargoRetraso = devolucion.TotalCargoRetraso,
                DesgloseRetraso = desglose,
                EstadoAlquiler = detalle.Alquiler.Estado
            };
        }
    }
}