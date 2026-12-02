using System;
using System.Collections.Generic;
using System.Text;


namespace ProyectoFinalGrupo3.DTO
{
    public class DisponibilidadEquipoDto
    {
        public string Codigo { get; set; } = "";
        public string Equipo { get; set; } = "";
        public string Categoria { get; set; } = "";
        public int CantidadTotal { get; set; }
        public int CantidadDisponible { get; set; }
        public bool Activo { get; set; }
    }
}
