
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Models;
using ProyectoFinalGrupo3.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ProyectoFinalGrupo3.ViewModels
{
    public partial class EquipoViewModel : ObservableObject
    {
        // Variables

        private readonly IEquipoService _equipoService;
        private readonly IExcelEquipoService _excelService;
        private readonly IArchivoDialogoService _archivoDialogoService;

        public ObservableCollection<EquipoDto> Equipos { get; } = new();

        public ObservableCollection<CategoriaDto> Categorias { get; } = new();

        private List<EquipoDto> _todosLosEquipos = new();

        public ObservableCollection<CategoriaDto> CategoriasFiltro { get; } = new();

        public ObservableCollection<string> EstadosFiltro { get; } = new()
        {
             "Todos",
             "Activos",
             "Inactivos"

        };

        // Propiedades

        [ObservableProperty]
        private string _textoBusqueda = string.Empty;

        [ObservableProperty]
        private int _categoriaFiltroId;

        [ObservableProperty]
        private string _estadoFiltro = "Todos";

        [ObservableProperty]
        private string _codigo = string.Empty;

        [ObservableProperty]
        private string _nombre = string.Empty;

        [ObservableProperty]
        private int _categoriaId;

        [ObservableProperty]
        private string _tarifaTexto = string.Empty;

        [ObservableProperty]
        private string _cantidadTexto = string.Empty;

        [ObservableProperty]
        private bool _activo = true;

        [ObservableProperty]
        private string _statusMessage = "Listo.";

        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ActualizarCommand))]
        [NotifyCanExecuteChangedFor(nameof(DesactivarCommand))]
        private EquipoDto? _selectedEquipo;


        // Constructor

        public EquipoViewModel(
            IEquipoService equipoService,
            IExcelEquipoService excelService,
            IArchivoDialogoService archivoDialogoService)
        {
            _equipoService = equipoService;
            _excelService = excelService;
            _archivoDialogoService = archivoDialogoService;
        }

        // Métodos

        [RelayCommand]
        private async Task CargarAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;

                var categorias = await _equipoService.ListarCategoriasAsync();

                Categorias.Clear();
                CategoriasFiltro.Clear();

                CategoriasFiltro.Add(new CategoriaDto()
                {
                    Id = 0,
                    Nombre = "Todas"
                });

                foreach (var categoria in categorias)
                {
                    Categorias.Add(categoria);
                    CategoriasFiltro.Add(categoria);
                }

                CategoriaFiltroId = 0;

                await CargarEquiposAsync();

                StatusMessage = "Catálogo cargado correctamente.";
            }
            catch (Exception ex)
            {
                StatusMessage = "Error al cargar el catálogo.";
                MessageBox.Show(ex.Message, "Catálogo");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task CargarEquiposAsync()
        {
            var equipos = await _equipoService.ListarAsync();

            _todosLosEquipos = equipos.ToList();

            AplicarFiltros();
        }


        private void AplicarFiltros()
        {
            var consulta = _todosLosEquipos.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                var texto = TextoBusqueda.Trim();

                consulta = consulta.Where(x =>
                    x.Codigo.Contains(texto, StringComparison.OrdinalIgnoreCase) ||
                    x.Nombre.Contains(texto, StringComparison.OrdinalIgnoreCase));
            }

            if (CategoriaFiltroId > 0)
            {
                consulta = consulta.Where(x =>
                    x.CategoriaId == CategoriaFiltroId);
            }

            if (EstadoFiltro == "Activos")
            {
                consulta = consulta.Where(x => x.Activo);
            }
            else if (EstadoFiltro == "Inactivos")
            {
                consulta = consulta.Where(x => !x.Activo);
            }

            var resultado = consulta.ToList();

            Equipos.Clear();

            foreach (var equipo in resultado)
                Equipos.Add(equipo);
        }


        partial void OnTextoBusquedaChanged(string value)
        {
            AplicarFiltros();
        }

        partial void OnCategoriaFiltroIdChanged(int value)
        {
            AplicarFiltros();
        }

        partial void OnEstadoFiltroChanged(string value)
        {
            AplicarFiltros();
        }

        [RelayCommand]
        private void LimpiarFiltros()
        {
            TextoBusqueda = string.Empty;
            CategoriaFiltroId = 0;
            EstadoFiltro = "Todos";

            AplicarFiltros();
        }





        [RelayCommand]
        private void Limpiar()
        {
            SelectedEquipo = null;
            Codigo = string.Empty;
            Nombre = string.Empty;
            CategoriaId = 0;
            TarifaTexto = string.Empty;
            CantidadTexto = string.Empty;
            Activo = true;
            StatusMessage = "Listo.";
        }

        [RelayCommand]
        private async Task AgregarAsync()
        {
            if (IsBusy) return;

            if (!TryLeerFormulario(out decimal tarifa, out int cantidad))
                return;

            try
            {
                IsBusy = true;

                var equipoNuevo = new CrearEquipoDto()
                {
                    Codigo = Codigo.Trim(),
                    Nombre = Nombre.Trim(),
                    CategoriaId = CategoriaId,
                    TarifaDiaria = tarifa,
                    CantidadTotal = cantidad,
                    Activo = Activo
                };

                await _equipoService.CrearAsync(equipoNuevo);

                await CargarEquiposAsync();

                Limpiar();

                StatusMessage = "Equipo registrado correctamente.";
            }
            catch (Exception ex)
            {
                StatusMessage = "Error al registrar el equipo.";
                MessageBox.Show(ex.Message, "Registrar equipo");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand(CanExecute = nameof(CanActualizar))]
        private async Task ActualizarAsync()
        {
            if (IsBusy || SelectedEquipo is null) return;

            if (!TryLeerFormulario(out decimal tarifa, out int cantidad))
                return;

            try
            {
                IsBusy = true;

                var equipoActualizar = new ActualizarEquipoDto()
                {
                    Id = SelectedEquipo.Id,
                    Codigo = Codigo.Trim(),
                    Nombre = Nombre.Trim(),
                    CategoriaId = CategoriaId,
                    TarifaDiaria = tarifa,
                    CantidadTotal = cantidad,
                    Activo = Activo
                };

                await _equipoService.ActualizarAsync(equipoActualizar);

                await CargarEquiposAsync();

                Limpiar();

                StatusMessage = "Equipo actualizado correctamente.";
            }
            catch (Exception ex)
            {
                StatusMessage = "Error al actualizar el equipo.";
                MessageBox.Show(ex.Message, "Actualizar equipo");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private bool CanActualizar()
        {
            return SelectedEquipo is not null;
        }

        [RelayCommand(CanExecute = nameof(CanDesactivar))]
        private async Task DesactivarAsync()
        {
            if (IsBusy || SelectedEquipo is null) return;

            var resultado = MessageBox.Show(
                "¿Desea desactivar el equipo seleccionado?",
                "Confirmar desactivación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultado != MessageBoxResult.Yes)
                return;

            try
            {
                IsBusy = true;

                await _equipoService.DesactivarAsync(SelectedEquipo.Id);

                await CargarEquiposAsync();

                Limpiar();

                StatusMessage = "Equipo desactivado correctamente.";
            }
            catch (Exception ex)
            {
                StatusMessage = "Error al desactivar el equipo.";
                MessageBox.Show(ex.Message, "Desactivar equipo");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private bool CanDesactivar()
        {
            return SelectedEquipo is not null &&
                   SelectedEquipo.Activo;
        }

        partial void OnSelectedEquipoChanged(EquipoDto? value)
        {
            if (value is null) return;

            Codigo = value.Codigo;
            Nombre = value.Nombre;
            CategoriaId = value.CategoriaId;
            TarifaTexto = value.TarifaDiaria.ToString(
                CultureInfo.CurrentCulture);
            CantidadTexto = value.CantidadTotal.ToString();
            Activo = value.Activo;
        }

        private bool TryLeerFormulario(
            out decimal tarifa, out int cantidad)
        {
            tarifa = 0;
            cantidad = 0;

            if (!decimal.TryParse(TarifaTexto, out tarifa))
            {
                StatusMessage = "Ingrese una tarifa diaria válida.";
                return false;
            }

            if (!int.TryParse(CantidadTexto, out cantidad))
            {
                StatusMessage = "Ingrese una cantidad válida.";
                return false;
            }

            return true;
        }

        [RelayCommand]
        private async Task DescargarPlantillaAsync()
        {
            if (IsBusy)
                return;

            var ruta = _archivoDialogoService.GuardarExcel(
                "PlantillaEquipos.xlsx");

            if (string.IsNullOrWhiteSpace(ruta))
                return;

            try
            {
                IsBusy = true;

                await _excelService.CrearPlantillaAsync(ruta);

                StatusMessage = "Plantilla descargada correctamente.";

                MessageBox.Show(
                    "La plantilla se ha generado correctamente.",
                    "Descargar plantilla",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                StatusMessage = "Error al generar la plantilla.";

                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task ExportarExcelAsync()
        {
            if (IsBusy)
                return;

            var ruta = _archivoDialogoService.GuardarExcel(
                "CatalogoEquipos.xlsx");

            if (string.IsNullOrWhiteSpace(ruta))
                return;

            try
            {
                IsBusy = true;

                var equipos = await _equipoService.ListarAsync();

                await _excelService.ExportarAsync(equipos, ruta);

                StatusMessage = "Equipos exportados correctamente.";

                MessageBox.Show(
                    "El catálogo se ha exportado correctamente.",
                    "Exportar Excel",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                StatusMessage = "Error al exportar los equipos.";

                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task ImportarExcelAsync()
        {
            if (IsBusy)
                return;

            var ruta = _archivoDialogoService.AbrirExcel();

            if (string.IsNullOrWhiteSpace(ruta))
                return;

            try
            {
                IsBusy = true;
                StatusMessage = "Importando equipos...";

                var filas = await _excelService.LeerAsync(ruta);

                if (filas.Count == 0)
                {
                    StatusMessage = "El archivo no contiene equipos.";

                    MessageBox.Show(
                        "El archivo no contiene datos para importar.",
                        "Importar Excel",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                if (filas.Count == 1 &&
                    filas[0].Fila == 1 &&
                    !filas[0].EsValida)
                {
                    StatusMessage = "Formato de Excel incorrecto.";

                    MessageBox.Show(
                        filas[0].Error,
                        "Importar Excel",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }

                var resultado = await _equipoService.ImportarAsync(filas);

                var registrados = resultado.Count(f => f.EsValida);

                var rechazados = resultado
                    .Where(f => !f.EsValida)
                    .ToList();

                await CargarEquiposAsync();

                var mensaje =
                    $"Filas procesadas: {resultado.Count}\n" +
                    $"Equipos registrados: {registrados}\n" +
                    $"Equipos rechazados: {rechazados.Count}";

                if (rechazados.Count > 0)
                {
                    mensaje += "\n\nDetalle de errores:\n";

                    foreach (var fila in rechazados)
                    {
                        mensaje +=
                            $"\nFila {fila.Fila}: {fila.Error}";
                    }
                }

                StatusMessage =
                    $"Importación finalizada. " +
                    $"Registrados: {registrados}. " +
                    $"Rechazados: {rechazados.Count}.";

                MessageBox.Show(
                    mensaje,
                    "Resultado de importación",
                    MessageBoxButton.OK,
                    rechazados.Count > 0
                        ? MessageBoxImage.Warning
                        : MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                StatusMessage = "Error durante la importación.";

                MessageBox.Show(
                    "No se pudo completar la importación.\n" +
                    "Es posible que algunos equipos ya se hayan registrado.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);

                try
                {
                    await CargarEquiposAsync();
                }
                catch
                {
                    StatusMessage =
                        "Error de importación. No se pudo actualizar el catálogo.";
                }
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}

