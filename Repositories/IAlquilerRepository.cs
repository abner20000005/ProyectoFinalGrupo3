using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.Repositories
{
    public interface IAlquilerRepository
    {
        Task<Alquiler> RegistrarAsync(CrearAlquilerDto solicitud);
    }
}
