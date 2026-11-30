using System;
using System.Collections.Generic;
using System.Text;
using ProyectoFinalGrupo3.DTO;

namespace ProyectoFinalGrupo3.Repositories
{
    public interface IDevolucionRepository
    {
        Task<ResultadoDevolucionDto> RegistrarDevolucionAtomicaAsync(
        RegistrarDevolucionDto solicitud,
        CancellationToken cancellationToken = default);
    }
}
