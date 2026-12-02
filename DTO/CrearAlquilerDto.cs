using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.DTO
{
    public class CrearAlquilerDto
    {
        public int ClienteId { get; set; }
        public DateTime FechaEntrega { get; set; }
        public DateTime FechaDevolucionPrevista { get; set; }
        public List<CrearAlquilerDetalleDto> Detalles { get; set; } = new();
    }

    public class CrearAlquilerDetalleDto
    {
        public int EquipoId { get; set; }
        public int Cantidad { get; set; }
    }
}
