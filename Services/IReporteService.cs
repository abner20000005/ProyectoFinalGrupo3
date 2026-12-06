using System;
using System.Collections.Generic;
using System.Text;
using ProyectoFinalGrupo3.DTO;

namespace ProyectoFinalGrupo3.Services
{
    public interface IReporteService
    {
        Task<ReportePeriodoDto> ObtenerReportePeriodoAsync(
            DateTime fechaDesde,
            DateTime fechaHasta,
            CancellationToken cancellationToken = default);

        Task<AlquilerReporteItemDto?> ObtenerAlquilerAsync(
            int alquilerId,
            CancellationToken cancellationToken = default);
    }
}
