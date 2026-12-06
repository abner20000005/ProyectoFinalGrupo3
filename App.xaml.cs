using System.Configuration;
using System.Data;
using System.Windows;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ProyectoFinalGrupo3.Data;
using ProyectoFinalGrupo3.Repositories;
using ProyectoFinalGrupo3.Services;
using ProyectoFinalGrupo3.ViewModels;
using ProyectoFinalGrupo3.Views;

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
            QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

            var builder = Host.CreateApplicationBuilder();
            builder.Services.AddDbContextFactory<AlquilerDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Alquiler")));
            builder.Services.AddTransient<MainWindow>();

            // Panel inicial - Persona 1
            builder.Services.AddTransient<PanelViewModel>();
            builder.Services.AddTransient<PanelView>();
            builder.Services.AddSingleton<IPanelRepository, PanelRepository>();
            builder.Services.AddSingleton<IPanelService, PanelService>();

            builder.Services.AddTransient<DevolucionesViewModel>();
            builder.Services.AddTransient<DevolucionesView>();
            builder.Services.AddSingleton<IDevolucionRepository, DevolucionRepository>();
            builder.Services.AddSingleton<IDevolucionService, DevolucionService>();

            // Modulo de catalogo de equipos
            builder.Services.AddTransient<EquipoViewModel>();
            builder.Services.AddTransient<EquipoView>();
            builder.Services.AddSingleton<IEquipoRepository, EquipoRepository>();
            builder.Services.AddSingleton<IEquipoService, EquipoService>();
            builder.Services.AddSingleton<IExcelEquipoService, ExcelEquipoService>();
            builder.Services.AddSingleton<IArchivoDialogoService, ArchivoDialogoService>();

            // Modulo de consultas - Persona 3
            builder.Services.AddTransient<ConsultasView>();
            builder.Services.AddSingleton<IConsultasRepository, ConsultasRepository>();
            builder.Services.AddSingleton<IConsultasService, ConsultasService>();

            // Modulo de consultas - Persona 3
            builder.Services.AddTransient<ConsultasViewModel>();
            builder.Services.AddTransient<ConsultasView>();
            builder.Services.AddSingleton<IConsultasRepository, ConsultasRepository>();
            builder.Services.AddSingleton<IConsultasService, ConsultasService>();

            // Módulo de alquileres
            builder.Services.AddSingleton<IAlquilerRepository, SqlAlquilerRepository>();
            builder.Services.AddSingleton<IAlquilerService, AlquilerService>();
            builder.Services.AddScoped<IAlquilerReporteRepository, AlquilerReporteRepository>();
            builder.Services.AddScoped<IReporteService, ReporteService>();
            builder.Services.AddTransient<IPdfAlquilerService, PdfAlquilerService>();

            // Pantalla de alquileres
            builder.Services.AddTransient<AlquileresViewModel>();
            builder.Services.AddTransient<AlquileresView>();

            // Modulo de clientes
            builder.Services.AddTransient<ClientesViewModel>();
            builder.Services.AddTransient<ClientesView>();
            builder.Services.AddTransient<ClienteEditorView>();

            builder.Services.AddSingleton<IClienteRepository, ClienteRepository>();
            builder.Services.AddSingleton<IClienteService, ClienteService>();
            _host = builder.Build();
        }
        private async void OnStartup(object sender, StartupEventArgs e)
        {
            await _host.StartAsync();
            // La app abre el menú principal; cada pantalla se abre desde ahí
            var main = _host.Services.GetRequiredService<MainWindow>();
            main.Show();
        }
        private async void OnExit(object sender, ExitEventArgs e)
        {
            await _host.StopAsync();
            _host.Dispose();
        }
    }

}
