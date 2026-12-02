using System;
using System.Collections.Generic;
using System.Text;


using ProyectoFinalGrupo3.DTO;

namespace ProyectoFinalGrupo3.Repositories
{
    public interface IConsultasRepository
    {
        Task<List<AlquilerConsultaDto>> ObtenerAlquileresAsync();

        Task<List<DisponibilidadEquipoDto>> ObtenerDisponibilidadAsync();
    }
}
