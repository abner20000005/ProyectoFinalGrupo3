using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.Models
{
    public class Alquiler
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime FechaEntrega { get; set; }
        public DateTime FechaDevolucionPrevista { get; set; }
        public int DiasFacturables { get; set; }
        public decimal Total { get; set; }
        public string Estado { get; set; } = "Activo";
        public Cliente Cliente { get; set; } = null!;
        public List<AlquilerDetalle> Detalles { get; set; } = new();
    }
}
