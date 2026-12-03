using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Repositories;

namespace ProyectoFinalGrupo3.Services
{
    public class PanelService : IPanelService
    {
        private readonly IPanelRepository _repository;

        public PanelService(IPanelRepository repository)
        {
            _repository = repository;
        }

        public Task<PanelResumenDto> ObtenerResumenAsync()
        {
            return _repository.ObtenerResumenAsync(DateTime.Today);
        }
    }
}
