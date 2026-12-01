
using ProyectoFinalGrupo3.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace ProyectoFinalGrupo3.Views
{
    public partial class EquipoView : UserControl
    {
        private readonly EquipoViewModel _viewModel;

        public EquipoView(EquipoViewModel viewModel)
        {
            InitializeComponent();

            _viewModel = viewModel;
            DataContext = _viewModel;

            Loaded += EquipoView_Loaded;
        }

        private async void EquipoView_Loaded(
            object sender, RoutedEventArgs e)
        {
            if (_viewModel.CargarCommand.CanExecute(null))
            {
                await _viewModel.CargarCommand.ExecuteAsync(null);
            }
        }
    }
}

