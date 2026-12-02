using System;
using System.Collections.Generic;
using System.Text;

using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Models;
using ProyectoFinalGrupo3.Repositories;

namespace ProyectoFinalGrupo3.Services
{
    public class ClienteService : IClienteService
    {
        private readonly IClienteRepository _repository;

        public ClienteService(IClienteRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<ClienteDto>> ListarAsync()
        {
            var clientes = await _repository.ObtenerTodosAsync();

            return clientes.Select(x => new ClienteDto
            {
                Id = x.Id,
                Nombre = x.Nombre,
                Identidad = x.Identidad,
                Telefono = x.Telefono,
                Correo = x.Correo,
                Activo = x.Activo
            }).ToList();
        }

        public async Task GuardarAsync(GuardarClienteDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Nombre))
                throw new Exception("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(dto.Identidad))
                throw new Exception("La identidad es obligatoria.");

            if (await _repository.ExisteIdentidadAsync(dto.Identidad.Trim(), dto.Id))
                throw new Exception("La identidad ya está registrada.");

            Cliente cliente = new Cliente
            {
                Id = dto.Id,
                Nombre = dto.Nombre.Trim(),
                Identidad = dto.Identidad.Trim(),
                Telefono = dto.Telefono.Trim(),
                Correo = dto.Correo.Trim(),
                Activo = dto.Activo
            };

            if (dto.Id == 0)
            {
                await _repository.AgregarAsync(cliente);
            }
            else
            {
                bool actualizado = await _repository.ActualizarAsync(cliente);

                if (!actualizado)
                    throw new Exception("No se encontró el cliente.");
            }
        }

        public async Task DesactivarAsync(int id)
        {
            Cliente? cliente = await _repository.ObtenerPorIdAsync(id);

            if (cliente == null)
                throw new Exception("No se encontró el cliente.");

            cliente.Activo = false;

            await _repository.ActualizarAsync(cliente);
        }
    }
}