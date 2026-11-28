using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.Models
{
    public class DevolucionDetalle
    {
        public int Id { get; set; }
        public int DevolucionId { get; set; }
        public int AlquilerDetalleId { get; set; }
        public int CantidadDevuelta { get; set; }
        public int DiasRetraso { get; set; }
        public decimal CargoRetraso { get; set; }
        public Devolucion Devolucion { get; set; } = null!;
        public AlquilerDetalle AlquilerDetalle { get; set; } = null!;
    }
}
