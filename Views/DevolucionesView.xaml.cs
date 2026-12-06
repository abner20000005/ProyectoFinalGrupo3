using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ProyectoFinalGrupo3.ViewModels;

namespace ProyectoFinalGrupo3.Views
{
    /// <summary>
    /// Lógica de interacción para DevolucionesView.xaml
    /// </summary>
    public partial class DevolucionesView : UserControl
    {
        private readonly DevolucionesViewModel _viewModel;

        public DevolucionesView(DevolucionesViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = _viewModel;
            Loaded += OnLoaded; //Evita cargas duplicadas innecesarias,Evita fugas de memoria o suscripciones repetidas
        }

        private async void OnLoaded(object sender, RoutedEventArgs e)
        {
            Loaded -= OnLoaded;
            await _viewModel.CargarAlquileresCommand.ExecuteAsync(null);
        }
    }
}