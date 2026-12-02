using System;
using System.Collections.Generic;
using System.Text;


using ProyectoFinalGrupo3.DTO;

namespace ProyectoFinalGrupo3.Services
{
    public interface IConsultasService
    {
        Task<IReadOnlyList<AlquilerConsultaDto>> ObtenerAlquileresAsync();

        Task<IReadOnlyList<DisponibilidadEquipoDto>> ObtenerDisponibilidadAsync();
    }
}
