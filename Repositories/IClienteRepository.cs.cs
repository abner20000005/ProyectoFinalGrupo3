using System;
using System.Collections.Generic;
using System.Text;

using ProyectoFinalGrupo3.Models;

namespace ProyectoFinalGrupo3.Repositories
{
    public interface IClienteRepository
    {
        Task<List<Cliente>> ObtenerTodosAsync();

        Task<Cliente?> ObtenerPorIdAsync(int id);

        Task<bool> ExisteIdentidadAsync(string identidad, int idExcluir = 0);

        Task<Cliente> AgregarAsync(Cliente cliente);

        Task<bool> ActualizarAsync(Cliente cliente);
    }
}