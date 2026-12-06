using ProyectoFinalGrupo3.ViewModels;
using System.Windows.Controls;

namespace ProyectoFinalGrupo3.Views
{
    public partial class AlquileresView : UserControl
    {
        public AlquileresView(AlquileresViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}