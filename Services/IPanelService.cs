using ProyectoFinalGrupo3.DTO;

namespace ProyectoFinalGrupo3.Services
{
    public interface IPanelService
    {
        Task<PanelResumenDto> ObtenerResumenAsync();
    }
}
