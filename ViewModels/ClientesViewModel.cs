
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace ProyectoFinalGrupo3.ViewModels
{
    public partial class ClientesViewModel : ObservableObject
    {
        private readonly IClienteService _service;

        private List<ClienteDto> _clientes = new();

        public ObservableCollection<ClienteDto> ClientesFiltrados { get; }
            = new();

        [ObservableProperty]
        private string textoBusqueda = string.Empty;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(EditarCommand))]
        [NotifyCanExecuteChangedFor(nameof(DesactivarCommand))]
        private ClienteDto? clienteSeleccionado;

        [ObservableProperty]
        private ClienteEditorViewModel? editorActual;

        [ObservableProperty]
        private bool mostrarEditor;

        public ClientesViewModel(IClienteService service)
        {
            _service = service;
            _ = CargarClientesAsync();
        }

        [RelayCommand]
        private async Task CargarClientesAsync()
        {
            try
            {
                var resultado = await _service.ListarAsync();

                _clientes = resultado.ToList();

                AplicarFiltro();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar clientes: " + ex.Message);
            }
        }

        public Task RecargarAsync()
        {
            return CargarClientesAsync();
        }

        [RelayCommand]
        private void Nuevo()
        {
            AbrirEditor(null);
        }

        [RelayCommand(CanExecute = nameof(HayClienteSeleccionado))]
        private void Editar()
        {
            if (ClienteSeleccionado == null)
                return;

            AbrirEditor(ClienteSeleccionado);
        }

        private void AbrirEditor(ClienteDto? cliente)
        {
            EditorActual = new ClienteEditorViewModel(
                _service,
                cliente);

            EditorActual.SolicitarCierre += async resultado =>
            {
                MostrarEditor = false;
                EditorActual = null;

                if (resultado == true)
                {
                    ClienteSeleccionado = null;
                    await RecargarAsync();
                }
            };

            MostrarEditor = true;
        }

        [RelayCommand]
        private void CerrarEditor()
        {
            MostrarEditor = false;
            EditorActual = null;
        }

        [RelayCommand(CanExecute = nameof(HayClienteSeleccionado))]
        private async Task DesactivarAsync()
        {
            if (ClienteSeleccionado == null)
                return;

            var respuesta = MessageBox.Show(
                "¿Desea desactivar este cliente?",
                "Confirmar",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (respuesta != MessageBoxResult.Yes)
                return;

            try
            {
                await _service.DesactivarAsync(
                    ClienteSeleccionado.Id);

                MessageBox.Show(
                    "Cliente desactivado correctamente.");

                ClienteSeleccionado = null;

                await CargarClientesAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al desactivar: " + ex.Message);
            }
        }

        [RelayCommand]
        private void LimpiarFiltro()
        {
            TextoBusqueda = string.Empty;
        }

        partial void OnTextoBusquedaChanged(string value)
        {
            AplicarFiltro();
        }

        private bool HayClienteSeleccionado()
        {
            return ClienteSeleccionado != null;
        }

        private void AplicarFiltro()
        {
            var resultado = _clientes.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                string busqueda = TextoBusqueda.Trim();

                resultado = resultado.Where(c =>
                    (c.Nombre ?? "").Contains(
                        busqueda,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    (c.Identidad ?? "").Contains(
                        busqueda,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    (c.Telefono ?? "").Contains(
                        busqueda,
                        StringComparison.OrdinalIgnoreCase)
                    ||
                    (c.Correo ?? "").Contains(
                        busqueda,
                        StringComparison.OrdinalIgnoreCase));
            }

            ClientesFiltrados.Clear();

            foreach (var cliente in resultado)
            {
                ClientesFiltrados.Add(cliente);
            }
        }
    }
}
