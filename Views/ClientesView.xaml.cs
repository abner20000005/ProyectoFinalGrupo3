
using System.Windows.Controls;
using ProyectoFinalGrupo3.ViewModels;

namespace ProyectoFinalGrupo3.Views
{
    public partial class ClientesView : UserControl
    {
        public ClientesView(ClientesViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
