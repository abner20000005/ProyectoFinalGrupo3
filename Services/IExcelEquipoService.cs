using ProyectoFinalGrupo3.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ProyectoFinalGrupo3.Services
{
    public interface IExcelEquipoService
    {
        Task CrearPlantillaAsync(string ruta);

        Task ExportarAsync(IEnumerable<EquipoDto> equipos, string ruta);

        Task<List<ImportacionesEquipoDto>> LeerAsync(string ruta);
    }
}
