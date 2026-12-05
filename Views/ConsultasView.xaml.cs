


using ProyectoFinalGrupo3.ViewModels;
using System.Windows.Controls;

namespace ProyectoFinalGrupo3.Views
{
    public partial class ConsultasView : UserControl
    {
        public ConsultasView(ConsultasViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
