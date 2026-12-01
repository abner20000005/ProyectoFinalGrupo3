
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.DTO
{
    public class ActualizarEquipoDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public decimal TarifaDiaria { get; set; }
        public int CantidadTotal { get; set; }
        public bool Activo { get; set; }
    }
}

