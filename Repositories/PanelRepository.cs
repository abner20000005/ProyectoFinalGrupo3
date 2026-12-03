using Microsoft.EntityFrameworkCore;
using ProyectoFinalGrupo3.Data;
using ProyectoFinalGrupo3.DTO;

namespace ProyectoFinalGrupo3.Repositories
{
    public class PanelRepository : IPanelRepository
    {
        private readonly IDbContextFactory<AlquilerDbContext> _factory;

        public PanelRepository(IDbContextFactory<AlquilerDbContext> factory)
        {
            _factory = factory;
        }

        public async Task<PanelResumenDto> ObtenerResumenAsync(DateTime hoy)
        {
            await using var db = await _factory.CreateDbContextAsync();

            hoy = hoy.Date;
            var inicioMes = new DateTime(hoy.Year, hoy.Month, 1);
            var finMes = inicioMes.AddMonths(1);

            var resumen = new PanelResumenDto();

            resumen.EquiposActivos = await db.Equipos.CountAsync(e => e.Activo);
            resumen.UnidadesDisponibles = await db.Equipos.Where(e => e.Activo).SumAsync(e => e.CantidadDisponible);
            resumen.AlquileresActivos = await db.Alquileres.CountAsync(a => a.Estado == "Activo");
            resumen.AlquileresVencidos = await db.Alquileres.CountAsync(a => a.Estado == "Activo" && a.FechaDevolucionPrevista < hoy);

            // Ingresos del mes = total de los alquileres entregados este mes
            resumen.IngresosMes = await db.Alquileres
                .Where(a => a.FechaEntrega >= inicioMes && a.FechaEntrega < finMes)
                .SumAsync(a => a.Total);

            // Alquileres activos, primero los que vencen antes
            var activos = await db.Alquileres
                .Include(a => a.Cliente)
                .Where(a => a.Estado == "Activo")
                .OrderBy(a => a.FechaDevolucionPrevista)
                .ToListAsync();

            foreach (var a in activos)
            {
                resumen.AlquileresPendientes.Add(new PanelAlquilerDto
                {
                    Id = a.Id,
                    Cliente = a.Cliente.Nombre,
                    FechaEntrega = a.FechaEntrega,
                    FechaDevolucionPrevista = a.FechaDevolucionPrevista,
                    Total = a.Total,
                    Estado = a.FechaDevolucionPrevista < hoy ? "Vencido" : "A tiempo"
                });
            }

            return resumen;
        }
    }
}
