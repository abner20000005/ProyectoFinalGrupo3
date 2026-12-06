using System;
using System.Collections.Generic;
using System.Text;
using ProyectoFinalGrupo3.DTO;

namespace ProyectoFinalGrupo3.Repositories
{
    public interface IReporteRepository
    {
        Task<ReportePeriodoDto> ObtenerReportePeriodoAsync(
             DateTime fechaDesde,
             DateTime fechaHasta,
             string? estadoFiltro = null,
             CancellationToken cancellationToken = default);
    }
}
