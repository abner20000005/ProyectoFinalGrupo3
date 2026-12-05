
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Models;
using ProyectoFinalGrupo3.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoFinalGrupo3.Services
{
    public class EquipoService : IEquipoService
    {
        private readonly IEquipoRepository _repository;

        public EquipoService(IEquipoRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<EquipoDto>> ListarAsync()
        {
            var listaEquipos = await _repository.ObtenerTodosAsync();

            var listaEquiposDto = listaEquipos.Select(e => new EquipoDto()
            {
                Id = e.Id,
                Codigo = e.Codigo,
                Nombre = e.Nombre,
                CategoriaId = e.CategoriaId,
                Categoria = e.Categoria.Nombre,
                TarifaDiaria = e.TarifaDiaria,
                CantidadTotal = e.CantidadTotal,
                CantidadDisponible = e.CantidadDisponible,
                Activo = e.Activo
            });

            return listaEquiposDto.ToList();
        }

        public async Task<EquipoDto> CrearAsync(CrearEquipoDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Codigo) ||
                string.IsNullOrWhiteSpace(dto.Nombre))
                throw new ArgumentException("El código y el nombre son obligatorios.");

            if (dto.Codigo.Trim().Length > 20)
                throw new ArgumentException("El código no puede superar los 20 caracteres.");

            if (dto.Nombre.Trim().Length > 120)
                throw new ArgumentException("El nombre no puede superar los 120 caracteres.");

            if (dto.TarifaDiaria <= 0 ||
                dto.TarifaDiaria > 9999999999999999.99m ||
                decimal.Round(dto.TarifaDiaria, 2) != dto.TarifaDiaria)
                throw new ArgumentException("La tarifa diaria debe ser mayor que cero y tener máximo dos decimales.");

            if (dto.CantidadTotal < 0)
                throw new ArgumentException("La cantidad total no puede ser negativa.");

            if (await _repository.ExisteCodigoAsync(dto.Codigo.Trim()))
                throw new ArgumentException("Ya existe un equipo con ese código.");

            var categorias = await _repository.ObtenerCategoriasAsync();

            var categoria = categorias.FirstOrDefault(x => x.Id == dto.CategoriaId);

            if (categoria is null)
                throw new ArgumentException("Seleccione una categoría válida.");

            var equipoNuevo = new Equipo()
            {
                Codigo = dto.Codigo.Trim(),
                Nombre = dto.Nombre.Trim(),
                CategoriaId = dto.CategoriaId,
                TarifaDiaria = dto.TarifaDiaria,
                CantidadTotal = dto.CantidadTotal,
                CantidadDisponible = dto.CantidadTotal,
                Activo = dto.Activo
            };

            var equipoAgregado = await _repository.AgregarAsync(equipoNuevo);

            var equipoDto = new EquipoDto()
            {
                Id = equipoAgregado.Id,
                Codigo = equipoAgregado.Codigo,
                Nombre = equipoAgregado.Nombre,
                CategoriaId = equipoAgregado.CategoriaId,
                Categoria = categoria.Nombre,
                TarifaDiaria = equipoAgregado.TarifaDiaria,
                CantidadTotal = equipoAgregado.CantidadTotal,
                CantidadDisponible = equipoAgregado.CantidadDisponible,
                Activo = equipoAgregado.Activo
            };

            return equipoDto;
        }

        public async Task ActualizarAsync(ActualizarEquipoDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Codigo) ||
                string.IsNullOrWhiteSpace(dto.Nombre))
                throw new ArgumentException("El código y el nombre son obligatorios.");

            if (dto.Codigo.Trim().Length > 20)
                throw new ArgumentException("El código no puede superar los 20 caracteres.");

            if (dto.Nombre.Trim().Length > 120)
                throw new ArgumentException("El nombre no puede superar los 120 caracteres.");

            if (dto.TarifaDiaria <= 0 ||
                dto.TarifaDiaria > 9999999999999999.99m ||
                decimal.Round(dto.TarifaDiaria, 2) != dto.TarifaDiaria)
                throw new ArgumentException("La tarifa diaria debe ser mayor que cero y tener máximo dos decimales.");

            if (dto.CantidadTotal < 0)
                throw new ArgumentException("La cantidad total no puede ser negativa.");

            var equipoActual = await _repository.ObtenerPorIdAsync(dto.Id);

            if (equipoActual is null)
                throw new KeyNotFoundException("Equipo inexistente.");

            if (await _repository.ExisteCodigoAsync(dto.Codigo.Trim(), dto.Id))
                throw new ArgumentException("Ya existe otro equipo con ese código.");

            var categorias = await _repository.ObtenerCategoriasAsync();

            if (!categorias.Any(x => x.Id == dto.CategoriaId))
                throw new ArgumentException("Seleccione una categoría válida.");

            int cantidadNoDisponible = equipoActual.CantidadTotal -
                                       equipoActual.CantidadDisponible;

            if (dto.CantidadTotal < cantidadNoDisponible)
                throw new ArgumentException("La cantidad total no puede ser menor que las unidades no disponibles.");

            var equipoActualizar = new Equipo()
            {
                Id = dto.Id,
                Codigo = dto.Codigo.Trim(),
                Nombre = dto.Nombre.Trim(),
                CategoriaId = dto.CategoriaId,
                TarifaDiaria = dto.TarifaDiaria,
                CantidadTotal = dto.CantidadTotal,
                CantidadDisponible = dto.CantidadTotal - cantidadNoDisponible,
                Activo = dto.Activo
            };

            var result = await _repository.ActualizarAsync(equipoActualizar);

            if (!result)
                throw new KeyNotFoundException("Equipo inexistente.");
        }

        public async Task DesactivarAsync(int id)
        {
            var result = await _repository.DesactivarAsync(id);

            if (!result)
                throw new KeyNotFoundException("Equipo inexistente.");
        }

        public async Task<IReadOnlyList<CategoriaDto>> ListarCategoriasAsync()
        {
            var listaCategorias = await _repository.ObtenerCategoriasAsync();

            var listaCategoriasDto = listaCategorias.Select(c => new CategoriaDto()
            {
                Id = c.Id,
                Nombre = c.Nombre
            });

            return listaCategoriasDto.ToList();
        }

        public async Task<List<ImportacionesEquipoDto>> ImportarAsync(List<ImportacionesEquipoDto> filas)
        {
            var categorias = await _repository.ObtenerCategoriasAsync();

            foreach (var fila in filas)
            {
                if (!fila.EsValida)
                    continue;

                var categoria = categorias.FirstOrDefault(c =>
                    string.Equals(
                        c.Nombre.Trim(),
                        fila.Categoria.Trim(),
                        StringComparison.OrdinalIgnoreCase));

                if (categoria is null)
                {
                    fila.Error = "La categoría no existe.";
                    continue;
                }

                try
                {
                    var dto = new CrearEquipoDto()
                    {
                        Codigo = fila.Codigo,
                        Nombre = fila.Nombre,
                        CategoriaId = categoria.Id,
                        TarifaDiaria = fila.TarifaDiaria,
                        CantidadTotal = fila.CantidadTotal,
                        Activo = true
                    };

                    await CrearAsync(dto);
                }
                catch (ArgumentException ex)
                {
                    fila.Error = ex.Message;
                }
            }

            return filas;
        }
    }
}

