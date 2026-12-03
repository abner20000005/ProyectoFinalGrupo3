using ProyectoFinalGrupo3.ViewModels;
using System.Windows;

namespace ProyectoFinalGrupo3.Views
{
    public partial class AlquileresView : Window
    {
        public AlquileresView(AlquileresViewModel viewModel)
        {
            InitializeComponent();

            // Conecta la ventana con su ViewModel.
            DataContext = viewModel;
        }
    }
}