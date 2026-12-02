using System;
using System.Collections.Generic;
using System.Text;


using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Repositories;

namespace ProyectoFinalGrupo3.Services
{
    public class ConsultasService : IConsultasService
    {
        private readonly IConsultasRepository _repository;

        public ConsultasService(IConsultasRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<AlquilerConsultaDto>> ObtenerAlquileresAsync()
        {
            return await _repository.ObtenerAlquileresAsync();
        }

        public async Task<IReadOnlyList<DisponibilidadEquipoDto>> ObtenerDisponibilidadAsync()
        {
            return await _repository.ObtenerDisponibilidadAsync();
        }
    }
}
