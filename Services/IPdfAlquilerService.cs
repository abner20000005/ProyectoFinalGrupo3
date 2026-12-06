using System;
using System.Collections.Generic;
using System.Text;
using ProyectoFinalGrupo3.DTO;

namespace ProyectoFinalGrupo3.Services
{
    public interface IPdfAlquilerService
    {
        byte[] GenerarPeriodo(ReportePeriodoDto reporte);
        byte[] GenerarAlquiler(AlquilerReporteItemDto alquiler);
    }
}
