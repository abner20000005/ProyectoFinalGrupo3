
using ProyectoFinalGrupo3.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.Repositories
{
    public interface IEquipoRepository
    {
        Task<List<Equipo>> ObtenerTodosAsync();
        Task<Equipo?> ObtenerPorIdAsync(int id);
        Task<Equipo> AgregarAsync(Equipo equipo);
        Task<bool> ActualizarAsync(Equipo equipo);
        Task<bool> DesactivarAsync(int id);
        Task<bool> ExisteCodigoAsync(string codigo, int? id = null);
        Task<List<Categoria>> ObtenerCategoriasAsync();
    }
}

