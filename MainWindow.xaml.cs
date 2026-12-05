using Microsoft.Extensions.DependencyInjection;
using ProyectoFinalGrupo3.Views;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ProyectoFinalGrupo3
{
    /// <summary>
    /// Ventana principal: menú a la izquierda y la pantalla elegida a la derecha.
    /// Para agregar una pantalla nueva: un botón en MainWindow.xaml y un Click aquí con Mostrar<SuVista>(sender).
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly IServiceProvider _services;

        public MainWindow(IServiceProvider services)
        {
            InitializeComponent();
            _services = services;
            Mostrar<PanelView>(Menu.Children[0]);
        }

        private void Mostrar<T>(object botonMenu) where T : notnull
        {
            // Las vistas se piden al Host, así reciben su ViewModel o servicio por el constructor
            var vista = _services.GetRequiredService<T>();

            if (vista is Window ventana)
            {
                // Temporal: mientras la pantalla siga siendo Window se abre aparte.
                // Cuando la cambien a UserControl se mostrará dentro del menú.
                ventana.Owner = this;
                ventana.Show();
                return;
            }

            Contenido.Content = vista;
            MarcarActivo((Button)botonMenu);
        }

        // Pinta de otro color el botón de la pantalla que se está viendo
        private void MarcarActivo(Button activo)
        {
            foreach (Button boton in Menu.Children)
            {
                boton.ClearValue(BackgroundProperty);
                boton.ClearValue(FontWeightProperty);
            }

            activo.Background = (Brush)FindResource("NavyHoverBrush");
            activo.FontWeight = FontWeights.SemiBold;
        }

        private void Panel_Click(object sender, RoutedEventArgs e) => Mostrar<PanelView>(sender);
        private void Equipos_Click(object sender, RoutedEventArgs e) => Mostrar<EquipoView>(sender);
        private void Clientes_Click(object sender, RoutedEventArgs e) => Mostrar<ClientesView>(sender);
        private void Alquileres_Click(object sender, RoutedEventArgs e) => Mostrar<AlquileresView>(sender);
        private void Devoluciones_Click(object sender, RoutedEventArgs e) => Mostrar<DevolucionesView>(sender);
        private void Consultas_Click(object sender, RoutedEventArgs e) => Mostrar<ConsultasView>(sender);
    }
}
