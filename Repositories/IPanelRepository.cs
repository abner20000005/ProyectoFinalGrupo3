using ProyectoFinalGrupo3.DTO;

namespace ProyectoFinalGrupo3.Repositories
{
    public interface IPanelRepository
    {
        Task<PanelResumenDto> ObtenerResumenAsync(DateTime hoy);
    }
}
