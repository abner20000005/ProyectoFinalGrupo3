using ProyectoFinalGrupo3.DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.Services
{
    public interface IAlquilerService
    {
        Task<AlquilerConsultaDto> RegistrarAsync(CrearAlquilerDto solicitud);
    }
}
