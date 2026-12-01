using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Models;
using ProyectoFinalGrupo3.Services;

namespace ProyectoFinalGrupo3.ViewModels;

public partial class DevolucionesViewModel : ObservableObject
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

    [RelayCommand]
    private async Task ConfirmarDevolucionAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            MensajeEstado = string.Empty;

            var resultado = await _devolucionService.RegistrarDevolucionAsync(
                new RegistrarDevolucionDto
                {
                    AlquilerDetalleId = AlquilerDetalleId,
                    CantidadDevuelta = CantidadDevuelta,
                    FechaDevolucion = FechaDevolucion
                });

            TotalCargoRetraso = resultado.TotalCargoRetraso;
            DesgloseRetraso = resultado.DesgloseRetraso;
            MensajeEstado =
                $"Equipo: {resultado.NombreEquipo} | Devuelto: {resultado.CantidadDevuelta} | " +
                $"Pendiente: {resultado.CantidadPendienteRestante} | Stock disponible: {resultado.CantidadDisponibleActual} | " +
                $"Cargo retraso: {resultado.CargoRetraso:C2}";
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
}