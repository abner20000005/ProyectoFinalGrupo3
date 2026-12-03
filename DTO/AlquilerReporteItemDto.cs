using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.DTO
{
    public class AlquilerReporteItemDto
    {
        public int AlquilerId { get ; set; }
        public string ClienteNombre { get; set; }
        public DateTime FechaEntrega {  get; set; }
        DateTime FechaDevolucionPrevista,
        int DiasFacturables,
        decimal Total,
        string Estado,
        IReadOnlyList<LineaAlquilerReporteDto> Lineas;

    }
    public class LineaAlquilerReporteDto
    {
        string EquipoCodigo,
        string EquipoNombre,
        int Cantidad,
        int CantidadDevuelta,
        decimal TarifaDiaria,
        decimal Subtotal;
    }
}
