using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProyectoFinalGrupo3.Data;
using ProyectoFinalGrupo3.Repositories;
using ProyectoFinalGrupo3.Services;
using ProyectoFinalGrupo3.ViewModels;
using ProyectoFinalGrupo3.Views;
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
            builder.Services.AddDbContextFactory<AlquilerDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Inventario")));
            builder.Services.AddTransient<MainWindow>();
            builder.Services.AddTransient<DevolucionesViewModel>();
            builder.Services.AddTransient<DevolucionesView>();
            builder.Services.AddSingleton<IDevolucionRepository, DevolucionRepository>();
            builder.Services.AddSingleton<IDevolucionService, DevolucionService>();

            // Modulo de catalogo de equipos
            builder.Services.AddTransient<EquipoViewModel>();
            builder.Services.AddTransient<EquipoView>();
            builder.Services.AddSingleton<IEquipoRepository, EquipoRepository>();
            builder.Services.AddSingleton<IEquipoService, EquipoService>();

            // Modulo de clientes - Persona 3
            builder.Services.AddTransient<ClientesView>();
            builder.Services.AddTransient<ClienteEditorView>();
            builder.Services.AddSingleton<IClienteRepository, ClienteRepository>();
            builder.Services.AddSingleton<IClienteService, ClienteService>();

            // Modulo de consultas - Persona 3
            builder.Services.AddTransient<ConsultasView>();
            builder.Services.AddSingleton<IConsultasRepository, ConsultasRepository>();
            builder.Services.AddSingleton<IConsultasService, ConsultasService>();

            // Módulo de alquileres
            builder.Services.AddSingleton<IAlquilerRepository, SqlAlquilerRepository>();
            builder.Services.AddSingleton<IAlquilerService, AlquilerService>();

            // Pantalla de alquileres
            builder.Services.AddTransient<AlquileresViewModel>();
            builder.Services.AddTransient<AlquileresView>();
            _host = builder.Build();
        }
        private async void OnStartup(object sender, StartupEventArgs e)
        {
            await _host.StartAsync();
            var main = _host.Services

            //Si necesitan ejecutar su pantalla View,
            //Cambien el nombre de MainWindow al nombre de su pantalla
            .GetRequiredService<AlquileresView>();
            main.Show();
        }
        private async void OnExit(object sender, ExitEventArgs e)
        {
            await _host.StopAsync();
            _host.Dispose();
        }
    }

}
