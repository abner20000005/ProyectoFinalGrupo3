using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Models;

namespace ProyectoFinalGrupo3.Services
{
    public interface IDevolucionService
    {
        (int DiasRetraso, decimal CargoRetraso, string Desglose) CalcularCargoRetraso(
            DateTime fechaDevolucionPrevista,
            DateTime fechaDevolucionReal,
            int unidadesPendientes,
            decimal tarifaDiaria);

        Task<ResultadoDevolucionDto> RegistrarDevolucionAsync(
            RegistrarDevolucionDto solicitud,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Alquiler>> ObtenerAlquileresPendientesAsync(
            CancellationToken cancellationToken = default);
    }
}