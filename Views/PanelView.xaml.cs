using ProyectoFinalGrupo3.ViewModels;
using System.Windows.Controls;

namespace ProyectoFinalGrupo3.Views
{
    public partial class PanelView : UserControl
    {
        public PanelView(PanelViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;

            // Al abrir el panel se cargan los datos
            Loaded += async (s, e) => await viewModel.CargarCommand.ExecuteAsync(null);
        }
    }
}
