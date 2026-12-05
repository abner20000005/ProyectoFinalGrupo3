
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace ProyectoFinalGrupo3.ViewModels
{
    public partial class ConsultasViewModel : ObservableObject
    {
        private readonly IConsultasService _service;

        public ObservableCollection<AlquilerConsultaDto> Alquileres { get; }
            = new();

        public ObservableCollection<DisponibilidadEquipoDto> Disponibilidad { get; }
            = new();

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ConsultarAlquileresCommand))]
        [NotifyCanExecuteChangedFor(nameof(ConsultarDisponibilidadCommand))]
        private bool isBusy;

        [ObservableProperty]
        private string mensajeEstado = string.Empty;

        public ConsultasViewModel(IConsultasService service)
        {
            _service = service;
        }

        private bool PuedeConsultar()
        {
            return !IsBusy;
        }

        [RelayCommand(CanExecute = nameof(PuedeConsultar))]
        private async Task ConsultarAlquileresAsync()
        {
            try
            {
                IsBusy = true;
                MensajeEstado = string.Empty;

                var resultado = await _service.ObtenerAlquileresAsync();

                Alquileres.Clear();

                foreach (var alquiler in resultado)
                {
                    Alquileres.Add(alquiler);
                }

                MensajeEstado = Alquileres.Count == 0
                    ? "No se encontraron alquileres."
                    : $"Se encontraron {Alquileres.Count} alquileres.";
            }
            catch (Exception ex)
            {
                MensajeEstado = "Error al consultar alquileres: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand(CanExecute = nameof(PuedeConsultar))]
        private async Task ConsultarDisponibilidadAsync()
        {
            try
            {
                IsBusy = true;
                MensajeEstado = string.Empty;

                var resultado = await _service.ObtenerDisponibilidadAsync();

                Disponibilidad.Clear();

                foreach (var equipo in resultado)
                {
                    Disponibilidad.Add(equipo);
                }

                MensajeEstado = Disponibilidad.Count == 0
                    ? "No se encontraron equipos."
                    : $"Se encontraron {Disponibilidad.Count} equipos.";
            }
            catch (Exception ex)
            {
                MensajeEstado = "Error al consultar disponibilidad: " + ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
