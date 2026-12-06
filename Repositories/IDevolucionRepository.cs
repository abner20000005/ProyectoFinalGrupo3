using System;
using System.Collections.Generic;
using System.Text;
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Models;

namespace ProyectoFinalGrupo3.Repositories
{
    public interface IDevolucionRepository
    {
        Task<ResultadoDevolucionDto> RegistrarDevolucionAtomicaAsync(
            RegistrarDevolucionDto solicitud,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Alquiler>> ObtenerAlquileresPendientesAsync(
            CancellationToken cancellationToken = default);
    }

}
