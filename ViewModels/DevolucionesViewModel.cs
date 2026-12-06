using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Models;
using ProyectoFinalGrupo3.Services;

namespace ProyectoFinalGrupo3.ViewModels;

public sealed partial class DevolucionesViewModel : ObservableObject
{
    private readonly IDevolucionService _devolucionService;

    public DevolucionesViewModel(IDevolucionService devolucionService)
    {
        _devolucionService = devolucionService;
    }

    [ObservableProperty]
    private int alquilerDetalleId;

    [ObservableProperty]
    private int cantidadDevuelta = 1;

    [ObservableProperty]
    private DateTime fechaDevolucion = DateTime.Today;

    [ObservableProperty]
    private string desgloseRetraso = string.Empty;

    [ObservableProperty]
    private decimal totalCargoRetraso;

    [ObservableProperty]
    private string mensajeEstado = string.Empty;

    [ObservableProperty]
    private bool isBusy;

    [ObservableProperty]
    private ObservableCollection<Alquiler> alquileres = new();

    [ObservableProperty]
    private Alquiler? alquilerSeleccionado;

    partial void OnAlquilerSeleccionadoChanged(Alquiler? value)
    {
        var primerDetallePendiente = value?.Detalles?
            .FirstOrDefault(d => d.Cantidad > d.CantidadDevuelta);

        if (primerDetallePendiente is not null)
        {
            AlquilerDetalleId = primerDetallePendiente.Id;
            int pendiente = primerDetallePendiente.Cantidad - primerDetallePendiente.CantidadDevuelta;
            CantidadDevuelta = pendiente > 0 ? 1 : 0;
        }
    }

    [RelayCommand]
    private async Task CargarAlquileresAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            MensajeEstado = string.Empty;

            var lista = await _devolucionService.ObtenerAlquileresPendientesAsync();
            Alquileres = new ObservableCollection<Alquiler>(lista ?? Enumerable.Empty<Alquiler>());

            if (Alquileres.Count == 0)
            {
                MensajeEstado = "No hay alquileres pendientes de devolución.";
            }
            else if (AlquilerSeleccionado is null)
            {
                AlquilerSeleccionado = Alquileres.FirstOrDefault();
            }
        }
        catch (Exception ex)
        {
            MensajeEstado = $"Error al cargar alquileres: {ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task ConfirmarDevolucionAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            MensajeEstado = string.Empty;

            var dto = new RegistrarDevolucionDto
            {
                AlquilerDetalleId = AlquilerDetalleId,
                CantidadDevuelta = CantidadDevuelta,
                FechaDevolucion = FechaDevolucion
            };

            var resultado = await _devolucionService.RegistrarDevolucionAsync(dto);

            TotalCargoRetraso = resultado.CargoRetraso;
            DesgloseRetraso = resultado.DesgloseRetraso ?? $"Cargo por retraso: {resultado.CargoRetraso:C2}";
            MensajeEstado = $"Devolución #{resultado.DevolucionId} registrada. Pendiente: {resultado.CantidadPendienteRestante}.";

            AlquilerSeleccionado = null;
            await CargarAlquileresAsync();
        }
        catch (Exception ex)
        {
            MensajeEstado = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }
    [RelayCommand]
    private void LimpiarCampos()
    {
        AlquilerSeleccionado = null;
        AlquilerDetalleId = 0;
        CantidadDevuelta = 1;
        FechaDevolucion = DateTime.Today;
        DesgloseRetraso = string.Empty;
        TotalCargoRetraso = 0m;
        MensajeEstado = string.Empty;
    }
}