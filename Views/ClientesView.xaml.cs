
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Services;
using System;
using System.Windows;

namespace ProyectoFinalGrupo3.Views
{
    public partial class ClientesView : Window
    {
        private readonly IClienteService _service;

        public ClientesView(IClienteService service)
        {
            InitializeComponent();
            _service = service;
            Loaded += ClientesView_Loaded;
        }

        private async void ClientesView_Loaded(object sender, RoutedEventArgs e)
        {
            await CargarClientesAsync();
        }

        private async Task CargarClientesAsync()
        {
            try
            {
                dgClientes.ItemsSource = await _service.ListarAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message);
            }
        }

        private async void btnNuevo_Click(object sender, RoutedEventArgs e)
        {
            ClienteEditorView ventana = new ClienteEditorView(_service);
            ventana.Owner = this;

            if (ventana.ShowDialog() == true)
                await CargarClientesAsync();
        }

        private async void btnEditar_Click(object sender, RoutedEventArgs e)
        {
            if (dgClientes.SelectedItem is not ClienteDto cliente)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            ClienteEditorView ventana = new ClienteEditorView(_service, cliente);
            ventana.Owner = this;

            if (ventana.ShowDialog() == true)
                await CargarClientesAsync();
        }

        private async void btnDesactivar_Click(object sender, RoutedEventArgs e)
        {
            if (dgClientes.SelectedItem is not ClienteDto cliente)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            if (MessageBox.Show(
                "¿Desea desactivar este cliente?",
                "Confirmar",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    await _service.DesactivarAsync(cliente.Id);
                    await CargarClientesAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private async void btnActualizar_Click(object sender, RoutedEventArgs e)
        {
            await CargarClientesAsync();
        }
    }
}
