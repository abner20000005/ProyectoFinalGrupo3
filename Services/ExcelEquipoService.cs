using ClosedXML.Excel;
using ProyectoFinalGrupo3.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;

namespace ProyectoFinalGrupo3.Services
{
    public class ExcelEquipoService : IExcelEquipoService
    {
        public Task CrearPlantillaAsync(string ruta)
        {
            return Task.Run(() =>
            {
                using var libro = new XLWorkbook();
                var hoja = libro.Worksheets.Add("Equipos");

                hoja.Cell(1, 1).Value = "Codigo";
                hoja.Cell(1, 2).Value = "Nombre";
                hoja.Cell(1, 3).Value = "Categoria";
                hoja.Cell(1, 4).Value = "TarifaDiaria";
                hoja.Cell(1, 5).Value = "CantidadTotal";

                var encabezado = hoja.Range(1, 1, 1, 5);

                encabezado.Style.Font.Bold = true;
                encabezado.Style.Font.FontColor = XLColor.White;
                encabezado.Style.Fill.BackgroundColor = XLColor.DarkBlue;

                hoja.Columns(1, 5).AdjustToContents();

                libro.SaveAs(ruta);
            });
        }

        public Task ExportarAsync(IEnumerable<EquipoDto> equipos, string ruta)
        {
            return Task.Run(() =>
            {
                using var libro = new XLWorkbook();
                var hoja = libro.Worksheets.Add("Equipos");

                hoja.Cell(1, 1).Value = "Codigo";
                hoja.Cell(1, 2).Value = "Nombre";
                hoja.Cell(1, 3).Value = "Categoria";
                hoja.Cell(1, 4).Value = "TarifaDiaria";
                hoja.Cell(1, 5).Value = "CantidadTotal";
                hoja.Cell(1, 6).Value = "CantidadDisponible";
                hoja.Cell(1, 7).Value = "Estado";

                int fila = 2;

                foreach (var equipo in equipos)
                {
                    hoja.Cell(fila, 1).Value = equipo.Codigo;
                    hoja.Cell(fila, 2).Value = equipo.Nombre;
                    hoja.Cell(fila, 3).Value = equipo.Categoria;
                    hoja.Cell(fila, 4).Value = equipo.TarifaDiaria;
                    hoja.Cell(fila, 5).Value = equipo.CantidadTotal;
                    hoja.Cell(fila, 6).Value = equipo.CantidadDisponible;
                    hoja.Cell(fila, 7).Value =
                        equipo.Activo ? "Activo" : "Inactivo";

                    fila++;
                }

                var encabezado = hoja.Range(1, 1, 1, 7);

                encabezado.Style.Font.Bold = true;
                encabezado.Style.Font.FontColor = XLColor.White;
                encabezado.Style.Fill.BackgroundColor = XLColor.DarkBlue;

                hoja.Column(4).Style.NumberFormat.Format = "#,##0.00";

                hoja.Columns(1, 7).AdjustToContents();

                libro.SaveAs(ruta);
            });
        }

        public Task<List<ImportacionesEquipoDto>> LeerAsync(string ruta)
        {
            return Task.Run(() =>
            {
                var filas = new List<ImportacionesEquipoDto>();

                using var archivo = new FileStream(
                    ruta,
                    FileMode.Open,
                    FileAccess.Read,
                    FileShare.ReadWrite);

                using var libro = new XLWorkbook(archivo);

                var hoja = libro.Worksheets.FirstOrDefault();

                if (hoja is null)
                    throw new InvalidOperationException(
                        "El libro no tiene hojas.");

                // Verificar si la hoja está completamente vacía
                if (hoja.IsEmpty())
                {
                    return filas;
                }

                var h1 = hoja.Cell(1, 1).GetString().Trim();
                var h2 = hoja.Cell(1, 2).GetString().Trim();
                var h3 = hoja.Cell(1, 3).GetString().Trim();
                var h4 = hoja.Cell(1, 4).GetString().Trim();
                var h5 = hoja.Cell(1, 5).GetString().Trim();

                if (h1 != "Codigo" ||
                    h2 != "Nombre" ||
                    h3 != "Categoria" ||
                    h4 != "TarifaDiaria" ||
                    h5 != "CantidadTotal")
                {
                    filas.Add(new ImportacionesEquipoDto
                    {
                        Fila = 1,
                        Error = "El archivo no tiene el formato correcto. " +
                                "Utilice la plantilla de importación de equipos."
                    });

                    return filas;
                }

                var ultimaFila = hoja.LastRowUsed()?.RowNumber() ?? 1;

                for (int i = 2; i <= ultimaFila; i++)
                {
                    if (hoja.Range(i, 1, i, 5).IsEmpty())
                        continue;

                    var equipo = new ImportacionesEquipoDto
                    {
                        Fila = i,
                        Codigo = hoja.Cell(i, 1).GetString().Trim(),
                        Nombre = hoja.Cell(i, 2).GetString().Trim(),
                        Categoria = hoja.Cell(i, 3).GetString().Trim()
                    };

                    var errores = new List<string>();

                    if (string.IsNullOrWhiteSpace(equipo.Codigo))
                        errores.Add("El código es obligatorio.");

                    if (string.IsNullOrWhiteSpace(equipo.Nombre))
                        errores.Add("El nombre es obligatorio.");

                    if (string.IsNullOrWhiteSpace(equipo.Categoria))
                        errores.Add("La categoría es obligatoria.");

                    if (!hoja.Cell(i, 4).TryGetValue<decimal>(
                        out var tarifa) || tarifa <= 0)
                    {
                        errores.Add("La tarifa diaria debe ser mayor que cero.");
                    }
                    else
                    {
                        equipo.TarifaDiaria = tarifa;
                    }

                    if (!hoja.Cell(i, 5).TryGetValue<decimal>(
                        out var cantidad) ||
                        cantidad < 0 ||
                        cantidad > int.MaxValue ||
                        cantidad != decimal.Truncate(cantidad))
                    {
                        errores.Add(
                            "La cantidad debe ser un número entero no negativo.");
                    }
                    else
                    {
                        equipo.CantidadTotal = (int)cantidad;
                    }

                    if (errores.Count > 0)
                        equipo.Error = string.Join(" ", errores);

                    filas.Add(equipo);
                }

                return filas;
            });
        }
    }
}
