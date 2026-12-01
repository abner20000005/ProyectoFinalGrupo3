
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.DTO
{
    public class ImportacionesEquipoDto
    {
        public int Fila { get; set; }
        public string Codigo { get; set; } = "";
        public string Nombre { get; set; } = "";
        public string Categoria { get; set; } = "";
        public decimal TarifaDiaria { get; set; }
        public int CantidadTotal { get; set; }
        public string? Error { get; set; }
        public bool EsValida => string.IsNullOrEmpty(Error);
    }
}

