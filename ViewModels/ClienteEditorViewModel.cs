
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Services;
using System;
using System.Threading.Tasks;
using System.Windows;

namespace ProyectoFinalGrupo3.ViewModels
{
    public partial class ClienteEditorViewModel : ObservableObject
    {
        private readonly IClienteService _service;
        private readonly int _id;

        public event Action<bool?>? SolicitarCierre;

        [ObservableProperty]
        private string nombre = string.Empty;

        [ObservableProperty]
        private string identidad = string.Empty;

        [ObservableProperty]
        private string telefono = string.Empty;

        [ObservableProperty]
        private string correo = string.Empty;

        [ObservableProperty]
        private bool activo = true;

        public ClienteEditorViewModel(
            IClienteService service,
            ClienteDto? cliente)
        {
            _service = service;

            if (cliente != null)
            {
                _id = cliente.Id;
                Nombre = cliente.Nombre;
                Identidad = cliente.Identidad;
                Telefono = cliente.Telefono;
                Correo = cliente.Correo;
                Activo = cliente.Activo;
            }
        }

        [RelayCommand]
        private async Task GuardarAsync()
        {
            try
            {
                await _service.GuardarAsync(new GuardarClienteDto
                {
                    Id = _id,
                    Nombre = Nombre,
                    Identidad = Identidad,
                    Telefono = Telefono,
                    Correo = Correo,
                    Activo = Activo
                });

                MessageBox.Show("Cliente guardado correctamente.");

                SolicitarCierre?.Invoke(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        [RelayCommand]
        private void Cancelar()
        {
            SolicitarCierre?.Invoke(false);
        }
    }
}
