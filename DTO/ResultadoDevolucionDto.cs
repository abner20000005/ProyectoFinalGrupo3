using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.DTO
{
    public class ResultadoDevolucionDto
    {
        public int DevolucionId { get; set; }
        public int AlquilerId { get; set; }
        public int AlquilerDetalleId { get; set; }
        public int CantidadDevuelta { get; set; }
        public int CantidadPendienteRestante { get; set; }
        public int DiasRetraso { get; set; }
        public decimal CargoRetraso { get; set; }
        public decimal TotalCargoRetraso { get; set; }
        public string DesgloseRetraso { get; set; } = string.Empty;
        public string EstadoAlquiler { get; set; } = string.Empty;
        public string NombreEquipo { get; init; } = string.Empty;
        public int CantidadDisponibleActual { get; init; }
    }
}
