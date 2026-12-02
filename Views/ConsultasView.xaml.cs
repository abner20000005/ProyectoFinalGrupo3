
using ProyectoFinalGrupo3.Services;
using System;
using System.Windows;

namespace ProyectoFinalGrupo3.Views
{
    public partial class ConsultasView : Window
    {
        private readonly IConsultasService _service;

        public ConsultasView(IConsultasService service)
        {
            InitializeComponent();
            _service = service;
        }

        private async void btnConsultarAlquileres_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                dgAlquileres.ItemsSource =
                    await _service.ObtenerAlquileresAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al consultar alquileres: " + ex.Message);
            }
        }

        private async void btnConsultarDisponibilidad_Click(
            object sender, RoutedEventArgs e)
        {
            try
            {
                dgDisponibilidad.ItemsSource =
                    await _service.ObtenerDisponibilidadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al consultar disponibilidad: " + ex.Message);
            }
        }
    }
}
