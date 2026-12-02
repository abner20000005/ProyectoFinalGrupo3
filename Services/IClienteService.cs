using System;
using System.Collections.Generic;
using System.Text;

using ProyectoFinalGrupo3.DTO;

namespace ProyectoFinalGrupo3.Services
{
    public interface IClienteService
    {
        Task<IReadOnlyList<ClienteDto>> ListarAsync();

        Task GuardarAsync(GuardarClienteDto dto);

        Task DesactivarAsync(int id);
    }
}