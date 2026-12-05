using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Services;

namespace ProyectoFinalGrupo3.ViewModels;

public partial class PanelViewModel : ObservableObject
{
    private readonly IPanelService _panelService;

    public PanelViewModel(IPanelService panelService)
    {
        _panelService = panelService;
    }

    [ObservableProperty] private int equiposActivos;
    [ObservableProperty] private int unidadesDisponibles;
    [ObservableProperty] private int alquileresActivos;
    [ObservableProperty] private int alquileresVencidos;
    [ObservableProperty] private decimal ingresosMes;
    [ObservableProperty] private string mensaje = string.Empty;

    public ObservableCollection<PanelAlquilerDto> AlquileresPendientes { get; } = new();

    [RelayCommand]
    private async Task CargarAsync()
    {
        try
        {
            var resumen = await _panelService.ObtenerResumenAsync();

            EquiposActivos = resumen.EquiposActivos;
            UnidadesDisponibles = resumen.UnidadesDisponibles;
            AlquileresActivos = resumen.AlquileresActivos;
            AlquileresVencidos = resumen.AlquileresVencidos;
            IngresosMes = resumen.IngresosMes;

            AlquileresPendientes.Clear();
            foreach (var alquiler in resumen.AlquileresPendientes)
                AlquileresPendientes.Add(alquiler);

            Mensaje = string.Empty;
        }
        catch (Exception ex)
        {
            Mensaje = "Error al cargar: " + ex.Message;
        }
    }
}
