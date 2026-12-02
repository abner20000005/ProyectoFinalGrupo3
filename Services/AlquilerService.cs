using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Repositories;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace ProyectoFinalGrupo3.Services
{
    public class AlquilerService : IAlquilerService
    {
        private readonly IAlquilerRepository _repository;

        public AlquilerService(
        IAlquilerRepository repository,
        IClienteService clienteService,
        IEquipoService equipoService)
        {
            _repository = repository;
            _clienteService = clienteService;
            _equipoService = equipoService;
        }

        private readonly IClienteService _clienteService;
        private readonly IEquipoService _equipoService;

        public async Task<AlquilerConsultaDto> RegistrarAsync(
            CrearAlquilerDto solicitud)
        {
            ArgumentNullException.ThrowIfNull(solicitud);

            if (solicitud.FechaEntrega.Date >
                solicitud.FechaDevolucionPrevista.Date)
            {
                throw new ArgumentException(
                    "La fecha de entrega no puede ser posterior a la devolución prevista.");
            }

            if (solicitud.Detalles is null ||
                solicitud.Detalles.Count == 0)
            {
                throw new ArgumentException(
                    "El alquiler debe incluir al menos un equipo.");
            }

            if (solicitud.Detalles.Any(d => d.EquipoId <= 0 || d.Cantidad <= 0))
            {
                throw new ArgumentException(
                    "Cada equipo debe ser válido y su cantidad debe ser mayor que cero.");
            }

            if (solicitud.Detalles
                .GroupBy(d => d.EquipoId)
                .Any(grupo => grupo.Count() > 1))
            {
                throw new ArgumentException(
                    "No repitas el mismo equipo; consolida sus cantidades en una sola línea.");
            }

            var clientes = await _clienteService.ListarAsync();

            var cliente = clientes.FirstOrDefault(c =>
                c.Id == solicitud.ClienteId && c.Activo);

            if (cliente is null)
            {
                throw new ArgumentException(
                    "Selecciona un cliente activo.");
            }

            var equipos = await _equipoService.ListarAsync();

            foreach (var detalle in solicitud.Detalles)
            {
                var equipo = equipos.FirstOrDefault(e =>
                    e.Id == detalle.EquipoId && e.Activo);

                if (equipo is null)
                {
                    throw new ArgumentException(
                        $"El equipo con ID {detalle.EquipoId} no existe o está inactivo.");
                }

                if (detalle.Cantidad > equipo.CantidadDisponible)
                {
                    throw new ArgumentException(
                        $"No hay suficientes unidades de {equipo.Nombre}. " +
                        $"Disponibles: {equipo.CantidadDisponible}.");
                }
            }

            var alquiler = await _repository.RegistrarAsync(solicitud);

            return new AlquilerConsultaDto
            {
                Id = alquiler.Id,
                Cliente = cliente.Nombre,
                FechaEntrega = alquiler.FechaEntrega,
                FechaDevolucionPrevista = alquiler.FechaDevolucionPrevista,
                Total = alquiler.Total,
                Estado = alquiler.Estado
            };
        }
    }
}
