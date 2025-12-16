using Microsoft.AspNetCore.Connections;
using Microsoft.EntityFrameworkCore;
using ElLapiz.Models;

namespace ElLapiz.Data
{
    public class ConeccionContext : DbContext
    {
        public ConeccionContext(DbContextOptions<ConeccionContext> options)
            : base(options)
        {
        }

        public DbSet<Categoria> Categoria { get; set; }
        public DbSet<Producto> Producto { get; set; }
        public DbSet<Cliente> Cliente { get; set; }
        public DbSet<Proveedor> Proveedor { get; set; }
        public DbSet<Rol> Rol { get; set; }
        public DbSet<Usuario> Usuario { get; set; }
        public DbSet<Negocio> Negocio { get; set; }
        public DbSet<Permiso> Permiso { get; set; }
        public DbSet<Compra> Compra { get; set; }
        public DbSet<Detalle_Compra> Detalle_Compra { get; set; }
        public DbSet<Venta> Venta { get; set; }
        public DbSet<Detalle_Venta> Detalle_Venta { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar relaciones y comportamientos
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.oCategoria)
                .WithMany()
                .HasForeignKey(p => p.IdCategoria)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Permiso>()
                .HasOne(p => p.oRol)
                .WithMany()
                .HasForeignKey(p => p.IdRol)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Compra>()
                .HasOne(c => c.oUsuario)
                .WithMany()
                .HasForeignKey(c => c.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Compra>()
                .HasOne(c => c.oProveedor)
                .WithMany()
                .HasForeignKey(c => c.IdProveedor)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Detalle_Compra>()
                .HasOne(dc => dc.oProducto)
                .WithMany()
                .HasForeignKey(dc => dc.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.oUsuario)
                .WithMany()
                .HasForeignKey(v => v.IdUsuario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Detalle_Venta>()
                .HasOne(dv => dv.oProducto)
                .WithMany()
                .HasForeignKey(dv => dv.IdProducto)
                .OnDelete(DeleteBehavior.Restrict);

            // Configurar precisión para decimales
            modelBuilder.Entity<Producto>()
                .Property(p => p.PrecioCompra)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Producto>()
                .Property(p => p.PrecioVenta)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Compra>()
                .Property(c => c.MontoTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Detalle_Compra>()
                .Property(dc => dc.PrecioCompra)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Detalle_Compra>()
                .Property(dc => dc.PrecioVenta)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Detalle_Compra>()
                .Property(dc => dc.MontoTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Venta>()
                .Property(v => v.MontoPago)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Venta>()
                .Property(v => v.MontoCambio)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Venta>()
                .Property(v => v.MontoTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Detalle_Venta>()
                .Property(dv => dv.PrecioVenta)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Detalle_Venta>()
                .Property(dv => dv.SubTotal)
                .HasPrecision(18, 2);
        }
    }
}