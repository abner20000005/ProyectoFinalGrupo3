using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Configuration;
using System.Data;
using System.Windows;

namespace ProyectoFinalGrupo3
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private readonly IHost _host;
        public App()
        {
            var builder = Host.CreateApplicationBuilder();
            _host = builder.Build();
        }
        private async void OnStartup(object sender, StartupEventArgs e)
        {
            await _host.StartAsync();
            var main = _host.Services
            .GetRequiredService<MainWindow>();
            main.Show();
        }
        private async void OnExit(object sender, ExitEventArgs e)
        {
            await _host.StopAsync();
            _host.Dispose();
        }
    }

}
