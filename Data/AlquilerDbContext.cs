using ProyectoFinalGrupo3.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ProyectoFinalGrupo3.Data
{
    public class AlquilerDbContext : DbContext
    {
        public AlquilerDbContext(
        DbContextOptions<AlquilerDbContext> options) : base(options) { }

        public DbSet<Categoria> Categorias => Set<Categoria>();
        public DbSet<Equipo> Equipos => Set<Equipo>();
        public DbSet<Cliente> Clientes => Set<Cliente>();
        public DbSet<Alquiler> Alquileres => Set<Alquiler>();
        public DbSet<AlquilerDetalle> AlquilerDetalles => Set<AlquilerDetalle>();
        public DbSet<Devolucion> Devoluciones => Set<Devolucion>();
        public DbSet<DevolucionDetalle> DevolucionDetalles => Set<DevolucionDetalle>();

        protected override void OnModelCreating(ModelBuilder mb)
        {
            mb.Entity<Categoria>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Nombre).IsRequired().HasMaxLength(50);
                e.HasIndex(x => x.Nombre).IsUnique();
                e.HasData(
                    new Categoria { Id = 1, Nombre = "Cámaras" },
                    new Categoria { Id = 2, Nombre = "Proyectores" },
                    new Categoria { Id = 3, Nombre = "Micrófonos" },
                    new Categoria { Id = 4, Nombre = "Parlantes" },
                    new Categoria { Id = 5, Nombre = "Accesorios" });
            });

            mb.Entity<Equipo>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Codigo).IsRequired().HasMaxLength(20);
                e.HasIndex(x => x.Codigo).IsUnique();
                e.Property(x => x.Nombre).IsRequired().HasMaxLength(120);
                e.Property(x => x.TarifaDiaria).HasPrecision(18, 2);
                e.HasOne(x => x.Categoria).WithMany(x => x.Equipos).HasForeignKey(x => x.CategoriaId).OnDelete(DeleteBehavior.Restrict);
            });

            mb.Entity<Cliente>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Nombre).IsRequired().HasMaxLength(120);
                e.Property(x => x.Identidad).IsRequired().HasMaxLength(20);
                e.HasIndex(x => x.Identidad).IsUnique();
                e.Property(x => x.Telefono).HasMaxLength(20);
                e.Property(x => x.Correo).HasMaxLength(100);
            });

            mb.Entity<Alquiler>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.FechaEntrega).HasColumnType("date");
                e.Property(x => x.FechaDevolucionPrevista).HasColumnType("date");
                e.Property(x => x.Total).HasPrecision(18, 2);
                e.Property(x => x.Estado).IsRequired().HasMaxLength(15);
                e.HasOne(x => x.Cliente).WithMany().HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
            });

            mb.Entity<AlquilerDetalle>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.TarifaDiaria).HasPrecision(18, 2);
                e.Property(x => x.Subtotal).HasPrecision(18, 2);
                e.HasIndex(x => new { x.AlquilerId, x.EquipoId }).IsUnique();
                e.HasOne(x => x.Alquiler).WithMany(x => x.Detalles).HasForeignKey(x => x.AlquilerId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.Equipo).WithMany().HasForeignKey(x => x.EquipoId).OnDelete(DeleteBehavior.Restrict);
            });

            mb.Entity<Devolucion>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.FechaDevolucion).HasColumnType("date");
                e.Property(x => x.TotalCargoRetraso).HasPrecision(18, 2);
                e.HasOne(x => x.Alquiler).WithMany().HasForeignKey(x => x.AlquilerId).OnDelete(DeleteBehavior.Restrict);
            });

            mb.Entity<DevolucionDetalle>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.CargoRetraso).HasPrecision(18, 2);
                e.HasOne(x => x.Devolucion).WithMany(x => x.Detalles).HasForeignKey(x => x.DevolucionId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.AlquilerDetalle).WithMany().HasForeignKey(x => x.AlquilerDetalleId).OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
