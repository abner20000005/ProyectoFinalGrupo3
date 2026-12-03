using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.DTO
{
    public class ReportePeriodoDto
    {
       public DateTime FechaDesde {  get; set; }
    public DateTime FechaHasta {  get; set; }
    public int CantidadAlquileres { get; set; }
    public decimal TotalFacturado { get; set; }
    public IReadOnlyList<AlquilerReporteItemDto>? Alquileres;

    }
}
