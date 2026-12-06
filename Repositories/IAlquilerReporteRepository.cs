using System;
using System.Collections.Generic;
using System.Text;
using ProyectoFinalGrupo3.DTO;

namespace ProyectoFinalGrupo3.Repositories
{
    public interface IAlquilerReporteRepository
    {
        Task<ReportePeriodoDto> ObtenerReportePeriodoAsync(
            DateTime fechaDesde,
            DateTime fechaHasta,
            CancellationToken cancellationToken = default);

        Task<AlquilerReporteItemDto?> ObtenerAlquilerReporteAsync(
            int alquilerId,
            CancellationToken cancellationToken = default);
    }
}
