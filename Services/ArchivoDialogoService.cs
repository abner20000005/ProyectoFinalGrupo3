using Microsoft.Win32;

namespace ProyectoFinalGrupo3.Services
{
    public class ArchivoDialogoService : IArchivoDialogoService
    {
        public string? AbrirExcel()
        {
            var dialogo = new OpenFileDialog
            {
                Title = "Seleccionar archivo Excel",
                Filter = "Archivos Excel (*.xlsx)|*.xlsx",
                Multiselect = false
            };

            return dialogo.ShowDialog() == true
                ? dialogo.FileName
                : null;
        }

        public string? GuardarExcel(string nombreSugerido)
        {
            var dialogo = new SaveFileDialog
            {
                Title = "Guardar archivo Excel",
                Filter = "Archivos Excel (*.xlsx)|*.xlsx",
                FileName = nombreSugerido,
                DefaultExt = ".xlsx",
                AddExtension = true,
                OverwritePrompt = true
            };

            return dialogo.ShowDialog() == true
                ? dialogo.FileName
                : null;
        }
    }
}
