using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Services;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace ProyectoFinalGrupo3.ViewModels
{
    public partial class AlquileresViewModel : ObservableObject
    {
        private readonly IAlquilerService _alquilerService;
        private readonly IClienteService _clienteService;
        private readonly IEquipoService _equipoService;
        private readonly IReporteService _reporteService;
        private readonly IPdfAlquilerService _pdfAlquilerService;

        private int _ultimoAlquilerId;

        // Datos que se muestran en los selectores de la pantalla.
        public ObservableCollection<ClienteDto> Clientes { get; } = new();
        public ObservableCollection<EquipoDto> Equipos { get; } = new();

        // Líneas agregadas al alquiler actual.
        public ObservableCollection<AlquilerLineaViewModel> Detalles { get; } = new();

        [ObservableProperty]
        private ClienteDto? clienteSeleccionado;

        [ObservableProperty]
        private EquipoDto? equipoSeleccionado;

        [ObservableProperty]
        private AlquilerLineaViewModel? detalleSeleccionado;

        [ObservableProperty]
        private int cantidad = 1;

        [ObservableProperty]
        private DateTime? fechaEntrega = DateTime.Today;

        [ObservableProperty]
        private DateTime? fechaDevolucionPrevista = DateTime.Today;

        [ObservableProperty]
        private DateTime fechaDesdePeriodo = DateTime.Today.AddMonths(-1);

        [ObservableProperty]
        private DateTime fechaHastaPeriodo = DateTime.Today;

        [ObservableProperty]
        private string mensajeEstado = "Cargando clientes y equipos...";

        [ObservableProperty]
        private bool isBusy;

        // El proyecto cobra como mínimo un día.
        public int DiasFacturables =>
            FechaEntrega is null || FechaDevolucionPrevista is null
                ? 1
                : Math.Max(
                    1,
                    (FechaDevolucionPrevista.Value.Date -
                     FechaEntrega.Value.Date).Days);

        // Suma los subtotales de todas las líneas del alquiler.
        public decimal TotalEstimado => Detalles.Sum(d => d.Subtotal);

        public AlquileresViewModel(
            IAlquilerService alquilerService,
            IClienteService clienteService,
            IEquipoService equipoService,
            IReporteService reporteService,
            IPdfAlquilerService pdfAlquilerService)
        {
            _alquilerService = alquilerService;
            _clienteService = clienteService;
            _equipoService = equipoService;
            _reporteService = reporteService;
            _pdfAlquilerService = pdfAlquilerService;

            // Carga los datos iniciales para llenar los selectores.
            _ = CargarDatosAsync();
        }

        // Actualiza los días y el total si cambian las fechas.
        partial void OnFechaEntregaChanged(DateTime? value)
        {
            ActualizarTotales();
        }

        partial void OnFechaDevolucionPrevistaChanged(DateTime? value)
        {
            ActualizarTotales();
        }

        [RelayCommand]
        private async Task CargarDatosAsync()
        {
            try
            {
                var clientes = await _clienteService.ListarAsync();
                Clientes.Clear();

                foreach (var cliente in clientes.Where(c => c.Activo))
                {
                    Clientes.Add(cliente);
                }

                var equipos = await _equipoService.ListarAsync();
                Equipos.Clear();

                foreach (var equipo in equipos
                    .Where(e => e.Activo && e.CantidadDisponible > 0))
                {
                    Equipos.Add(equipo);
                }

                MensajeEstado = "Clientes y equipos cargados.";
            }
            catch (Exception ex)
            {
                MensajeEstado = $"No se pudieron cargar los datos: {ex.Message}";
            }
        }

        [RelayCommand]
        private void AgregarEquipo()
        {
            var equipo = EquipoSeleccionado;

            if (equipo is null)
            {
                MensajeEstado = "Selecciona un equipo.";
                return;
            }

            if (Cantidad <= 0)
            {
                MensajeEstado = "La cantidad debe ser mayor que cero.";
                return;
            }

            if (Cantidad > equipo.CantidadDisponible)
            {
                MensajeEstado =
                    $"Solo hay {equipo.CantidadDisponible} unidad(es) disponibles.";
                return;
            }

            if (Detalles.Any(d => d.EquipoId == equipo.Id))
            {
                MensajeEstado =
                    "Ese equipo ya está en la lista. Consolida la cantidad en una sola línea.";
                return;
            }

            // Guarda en la línea la tarifa vigente del catálogo.
            var detalle = new AlquilerLineaViewModel(
                equipo.Id,
                equipo.Nombre,
                Cantidad,
                equipo.TarifaDiaria,
                DiasFacturables);

            Detalles.Add(detalle);

            EquipoSeleccionado = null;
            Cantidad = 1;
            ActualizarTotales();

            MensajeEstado = "Equipo agregado al alquiler.";
        }

        [RelayCommand]
        private void QuitarEquipo()
        {
            if (DetalleSeleccionado is null)
            {
                MensajeEstado = "Selecciona una línea para quitar.";
                return;
            }

            Detalles.Remove(DetalleSeleccionado);
            DetalleSeleccionado = null;
            ActualizarTotales();

            MensajeEstado = "Línea quitada del alquiler.";
        }

        [RelayCommand]
        private async Task ConfirmarAlquilerAsync()
        {
            if (IsBusy)
                return;

            if (ClienteSeleccionado is null)
            {
                MensajeEstado = "Selecciona un cliente.";
                return;
            }

            if (FechaEntrega is null || FechaDevolucionPrevista is null)
            {
                MensajeEstado = "Selecciona las dos fechas.";
                return;
            }

            if (Detalles.Count == 0)
            {
                MensajeEstado = "Agrega al menos un equipo.";
                return;
            }

            try
            {
                IsBusy = true;

                // El servicio valida la solicitud y el repositorio la guarda.
                var resultado = await _alquilerService.RegistrarAsync(
                    new CrearAlquilerDto
                    {
                        ClienteId = ClienteSeleccionado.Id,
                        FechaEntrega = FechaEntrega.Value,
                        FechaDevolucionPrevista =
                            FechaDevolucionPrevista.Value,
                        Detalles = Detalles.Select(d =>
                            new CrearAlquilerDetalleDto
                            {
                                EquipoId = d.EquipoId,
                                Cantidad = d.Cantidad
                            }).ToList()
                    });

                _ultimoAlquilerId = resultado.Id;

                MensajeEstado =
                    $"Alquiler #{resultado.Id} registrado. Total: {resultado.Total:C2}.";

                Detalles.Clear();
                ActualizarTotales();

                // Recarga las cantidades disponibles después del alquiler.
                await CargarDatosAsync();
            }
            catch (Exception ex)
            {
                MensajeEstado = $"No se pudo registrar el alquiler: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void LimpiarFormulario()
        {
            ClienteSeleccionado = null;
            EquipoSeleccionado = null;
            DetalleSeleccionado = null;
            Cantidad = 1;
            FechaEntrega = DateTime.Today;
            FechaDevolucionPrevista = DateTime.Today;
            Detalles.Clear();

            ActualizarTotales();
            MensajeEstado = "Formulario limpio.";
        }

        [RelayCommand]
        private async Task ExportarPeriodoPdfAsync()
        {
            if (IsBusy)
                return;

            var dialog = new SaveFileDialog
            {
                Title = "Guardar Reporte de Período en PDF",
                Filter = "Archivo PDF (*.pdf)|*.pdf",
                FileName = $"Reporte_Alquileres_{FechaDesdePeriodo:yyyyMMdd}_{FechaHastaPeriodo:yyyyMMdd}.pdf"
            };

            if (dialog.ShowDialog() != true)
                return;

            try
            {
                IsBusy = true;

                var reporte = await _reporteService.ObtenerReportePeriodoAsync(
                    FechaDesdePeriodo,
                    FechaHastaPeriodo);

                var bytes = _pdfAlquilerService.GenerarPeriodo(reporte);
                await File.WriteAllBytesAsync(dialog.FileName, bytes);

                Process.Start(new ProcessStartInfo
                {
                    FileName = dialog.FileName,
                    UseShellExecute = true
                });

                MensajeEstado =
                    $"PDF generado ({reporte.CantidadAlquileres} alquileres, Total: {reporte.TotalFacturado:C2}).";
            }
            catch (Exception ex)
            {
                MensajeEstado = $"No se pudo generar el PDF: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task ExportarUltimoAlquilerPdfAsync()
        {
            if (IsBusy)
                return;

            if (_ultimoAlquilerId <= 0)
            {
                MensajeEstado = "Primero confirma un alquiler para generar su PDF.";
                return;
            }

            var dialog = new SaveFileDialog
            {
                Title = "Guardar Comprobante de Alquiler en PDF",
                Filter = "Archivo PDF (*.pdf)|*.pdf",
                FileName = $"Alquiler_{_ultimoAlquilerId}.pdf"
            };

            if (dialog.ShowDialog() != true)
                return;

            try
            {
                IsBusy = true;

                var alquiler = await _reporteService.ObtenerAlquilerAsync(_ultimoAlquilerId);
                if (alquiler is null)
                {
                    MensajeEstado = "No se encontró el alquiler para exportar.";
                    return;
                }

                var bytes = _pdfAlquilerService.GenerarAlquiler(alquiler);
                await File.WriteAllBytesAsync(dialog.FileName, bytes);

                Process.Start(new ProcessStartInfo
                {
                    FileName = dialog.FileName,
                    UseShellExecute = true
                });

                MensajeEstado = $"PDF del alquiler #{_ultimoAlquilerId} generado.";
            }
            catch (Exception ex)
            {
                MensajeEstado = $"No se pudo generar el PDF: {ex.Message}";
            }
            finally
            {
                IsBusy = false;
            }
        }

        // Recalcula el subtotal de cada línea cuando cambian las fechas.
        private void ActualizarTotales()
        {
            foreach (var detalle in Detalles)
            {
                detalle.DiasFacturables = DiasFacturables;
            }

            OnPropertyChanged(nameof(DiasFacturables));
            OnPropertyChanged(nameof(TotalEstimado));
        }
    }

    // Datos que la vista necesita mostrar por cada equipo del alquiler.
    public partial class AlquilerLineaViewModel : ObservableObject
    {
        public int EquipoId { get; }
        public string NombreEquipo { get; }
        public int Cantidad { get; }
        public decimal TarifaDiaria { get; }

        private int _diasFacturables;

        public int DiasFacturables
        {
            get => _diasFacturables;
            set
            {
                if (SetProperty(ref _diasFacturables, value))
                {
                    OnPropertyChanged(nameof(Subtotal));
                }
            }
        }

        public decimal Subtotal =>
            TarifaDiaria * Cantidad * DiasFacturables;

        public AlquilerLineaViewModel(
            int equipoId,
            string nombreEquipo,
            int cantidad,
            decimal tarifaDiaria,
            int diasFacturables)
        {
            EquipoId = equipoId;
            NombreEquipo = nombreEquipo;
            Cantidad = cantidad;
            TarifaDiaria = tarifaDiaria;
            _diasFacturables = diasFacturables;
        }
    }
}