using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Models;
using ProyectoFinalGrupo3.Repositories;

namespace ProyectoFinalGrupo3.Services
{
    public class DevolucionService : IDevolucionService
    {
        private const decimal PorcentajeRecargo = 0.20m;
        private readonly IDevolucionRepository _devolucionRepository;

        public DevolucionService(IDevolucionRepository devolucionRepository)
        {
            _devolucionRepository = devolucionRepository;
        }

        public (int DiasRetraso, decimal CargoRetraso, string Desglose) CalcularCargoRetraso(
            DateTime fechaDevolucionPrevista,
            DateTime fechaDevolucionReal,
            int unidadesPendientes,
            decimal tarifaDiaria)
        {
            if (unidadesPendientes < 0)
                unidadesPendientes = 0;

            if (tarifaDiaria < 0m)
                tarifaDiaria = 0m;

            int diasRetraso = (fechaDevolucionReal.Date - fechaDevolucionPrevista.Date).Days;
            if (diasRetraso < 0)
                diasRetraso = 0;

            decimal cargo = Math.Round(
                diasRetraso * unidadesPendientes * (tarifaDiaria * PorcentajeRecargo),
                2,
                MidpointRounding.AwayFromZero);

            if (cargo < 0m)
                cargo = 0m;

            string desglose =
                $"{diasRetraso} día(s) de retraso × {unidadesPendientes} unidad(es) pendiente(s) × 20% de {tarifaDiaria:C2} = {cargo:C2}";

            return (diasRetraso, cargo, desglose);
        }

        public async Task<ResultadoDevolucionDto> RegistrarDevolucionAsync(
            RegistrarDevolucionDto solicitud,
            CancellationToken cancellationToken = default)
        {
            ArgumentNullException.ThrowIfNull(solicitud);

            if (solicitud.AlquilerDetalleId <= 0)
                throw new ArgumentException("Debe seleccionar un detalle de alquiler válido.", nameof(solicitud));

            if (solicitud.CantidadDevuelta <= 0)
                throw new ArgumentException("La cantidad devuelta debe ser un entero positivo.", nameof(solicitud));

            return await _devolucionRepository.RegistrarDevolucionAtomicaAsync(solicitud, cancellationToken);
        }

        public async Task<IReadOnlyList<Alquiler>> ObtenerAlquileresPendientesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _devolucionRepository.ObtenerAlquileresPendientesAsync(cancellationToken);
        }
    }
}