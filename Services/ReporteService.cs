using System;
using System.Threading;
using System.Threading.Tasks;
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Repositories;

namespace ProyectoFinalGrupo3.Services
{
    public class ReporteService : IReporteService
    {
        private readonly IAlquilerReporteRepository _repository;

        public ReporteService(IAlquilerReporteRepository repository)
        {
            _repository = repository;
        }

        public async Task<ReportePeriodoDto> ObtenerReportePeriodoAsync(
            DateTime fechaDesde,
            DateTime fechaHasta,
            CancellationToken cancellationToken = default)
        {
            if (fechaHasta.Date < fechaDesde.Date)
                throw new ArgumentException("La fecha hasta no puede ser menor que la fecha desde.");

            return await _repository.ObtenerReportePeriodoAsync(fechaDesde, fechaHasta, cancellationToken);
        }

        public Task<AlquilerReporteItemDto?> ObtenerAlquilerAsync(
            int alquilerId,
            CancellationToken cancellationToken = default)
        {
            if (alquilerId <= 0)
                throw new ArgumentException("El ID de alquiler debe ser mayor que cero.", nameof(alquilerId));

            return _repository.ObtenerAlquilerReporteAsync(alquilerId, cancellationToken);
        }
    }
}