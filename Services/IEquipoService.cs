
using ProyectoFinalGrupo3.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.Services
{
    public interface IEquipoService
    {
        Task<IReadOnlyList<EquipoDto>> ListarAsync();
        Task<EquipoDto> CrearAsync(CrearEquipoDto dto);
        Task ActualizarAsync(ActualizarEquipoDto dto);
        Task DesactivarAsync(int id);
        Task<IReadOnlyList<CategoriaDto>> ListarCategoriasAsync();
        Task<List<ImportacionesEquipoDto>> ImportarAsync(List<ImportacionesEquipoDto> filas);
    }
}

