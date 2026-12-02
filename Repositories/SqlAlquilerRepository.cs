using Microsoft.EntityFrameworkCore;
using ProyectoFinalGrupo3.Data;
using ProyectoFinalGrupo3.DTO;
using ProyectoFinalGrupo3.Models;

namespace ProyectoFinalGrupo3.Repositories
{
    public class SqlAlquilerRepository : IAlquilerRepository
    {
        private readonly IDbContextFactory<AlquilerDbContext> _contextFactory;

        public SqlAlquilerRepository(
            IDbContextFactory<AlquilerDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<Alquiler> RegistrarAsync(
        CrearAlquilerDto solicitud)
        {
            ArgumentNullException.ThrowIfNull(solicitud);

            await using var context =
                await _contextFactory.CreateDbContextAsync();

            await using var transaction =
                await context.Database.BeginTransactionAsync();

            try
            {
                var cliente = await context.Clientes.FirstOrDefaultAsync(c =>c.Id == solicitud.ClienteId && c.Activo);

                if (cliente is null)
                {
                    throw new InvalidOperationException(
                        "El cliente no existe o está inactivo.");
                }

                var diasFacturables = Math.Max(
                    1,
                    (solicitud.FechaDevolucionPrevista.Date -
                     solicitud.FechaEntrega.Date).Days);

                var alquiler = new Alquiler
                {
                    ClienteId = cliente.Id,
                    FechaEntrega = solicitud.FechaEntrega.Date,
                    FechaDevolucionPrevista =
                        solicitud.FechaDevolucionPrevista.Date,
                    DiasFacturables = diasFacturables,
                    Estado = "Activo",
                    Total = 0m
                };

                foreach (var linea in solicitud.Detalles)
                {
                    var equipo = await context.Equipos
                        .FirstOrDefaultAsync(e =>
                            e.Id == linea.EquipoId && e.Activo);

                    if (equipo is null)
                    {
                        throw new InvalidOperationException(
                            $"El equipo con ID {linea.EquipoId} no existe o está inactivo.");
                    }

                    if (linea.Cantidad > equipo.CantidadDisponible)
                    {
                        throw new InvalidOperationException(
                            $"No hay suficientes unidades de {equipo.Nombre}. " +
                            $"Disponibles: {equipo.CantidadDisponible}.");
                    }

                    var subtotal =
                        diasFacturables * equipo.TarifaDiaria * linea.Cantidad;

                    alquiler.Detalles.Add(new AlquilerDetalle
                    {
                        EquipoId = equipo.Id,
                        Cantidad = linea.Cantidad,
                        TarifaDiaria = equipo.TarifaDiaria,
                        Subtotal = subtotal,
                        CantidadDevuelta = 0
                    });

                    alquiler.Total += subtotal;
                    equipo.CantidadDisponible -= linea.Cantidad;
                }

                context.Alquileres.Add(alquiler);

                await context.SaveChangesAsync();
                await transaction.CommitAsync();

                return alquiler;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}