using System;
using System.Collections.Generic;
using System.Text;
using ProyectoFinalGrupo3.DTO;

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
    }
}
