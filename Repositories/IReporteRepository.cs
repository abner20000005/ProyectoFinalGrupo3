using System;
using System.Collections.Generic;
using System.Text;
using ProyectoFinalGrupo3.DTO;

namespace ProyectoFinalGrupo3.Repositories
{
    public interface IReporteRepository
    {
        Task<ReportePeriodoDto> ObtenerAlquileresPorPeriodoAsync(
        DateTime fechaDesde,
        DateTime fechaHasta,
        CancellationToken cancellationToken = default);
    }
}
