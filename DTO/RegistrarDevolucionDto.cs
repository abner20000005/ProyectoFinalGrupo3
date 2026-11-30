using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.DTO
{
    public class RegistrarDevolucionDto
    {
        public int AlquilerDetalleId { get; set; }
        public int CantidadDevuelta { get; set; }
        public DateTime FechaDevolucion { get; set; }
    }
}
