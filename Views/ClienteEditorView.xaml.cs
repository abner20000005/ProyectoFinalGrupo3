
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Services;
using System;
using System.Windows;

namespace ProyectoFinalGrupo3.Views
{
    public partial class ClienteEditorView : Window
    {
        private readonly IClienteService _service;
        private readonly int _id;

        public ClienteEditorView(IClienteService service)
        {
            InitializeComponent();
            _service = service;
        }

        public ClienteEditorView(IClienteService service, ClienteDto cliente)
        {
            InitializeComponent();

            _service = service;
            _id = cliente.Id;

            Title = "Editar Cliente";

            txtNombre.Text = cliente.Nombre;
            txtIdentidad.Text = cliente.Identidad;
            txtTelefono.Text = cliente.Telefono;
            txtCorreo.Text = cliente.Correo;
            chkActivo.IsChecked = cliente.Activo;
        }

        private async void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                await _service.GuardarAsync(new GuardarClienteDto
                {
                    Id = _id,
                    Nombre = txtNombre.Text,
                    Identidad = txtIdentidad.Text,
                    Telefono = txtTelefono.Text,
                    Correo = txtCorreo.Text,
                    Activo = chkActivo.IsChecked == true
                });

                MessageBox.Show("Cliente guardado correctamente.");
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }
    }
}
