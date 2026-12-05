using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.DTO
{
    public class AlquilerReporteItemDto
    {
        public int AlquilerId { get ; set; }
        public string ClienteNombre { get; set; } = string.Empty;
        public DateTime FechaEntrega {  get; set; }
        public DateTime FechaDevolucionPrevista { get; set; }
        public int DiasFacturables { get; set; }
        public decimal Total {  get; set; }
        public string Estado { get; set; } = string.Empty;
        public IReadOnlyList<LineaAlquilerReporteDto>? Lineas;

    }
    public class LineaAlquilerReporteDto
    {
        public string EquipoCodigo { get; set; } = string.Empty;
        public string EquipoNombre { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public int CantidadDevuelta { get; set; }
        public decimal TarifaDiaria { get; set; }
        public decimal Subtotal { get; set; }
    }
}
