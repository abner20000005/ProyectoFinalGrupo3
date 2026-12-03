using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.Services
{
    public interface IArchivoDialogoService
    {
        string? AbrirExcel();

        string? GuardarExcel(string nombreSugerido);
    }
}
