using System;
using System.Collections.Generic;
using System.Text;


namespace ProyectoFinalGrupo3.DTO
{
    public class AlquilerConsultaDto
    {
        public int Id { get; set; }
        public string Cliente { get; set; } = "";
        public DateTime FechaEntrega { get; set; }
        public DateTime FechaDevolucionPrevista { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = "";
    }
}
