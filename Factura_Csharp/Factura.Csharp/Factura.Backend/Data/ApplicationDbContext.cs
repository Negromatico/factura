using Microsoft.EntityFrameworkCore;
using Factura.Backend.Models;

namespace Factura.Backend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets - Tablas de la base de datos
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Models.Factura> Facturas { get; set; }
        public DbSet<DetalleFactura> DetallesFactura { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de relaciones

            // Relación Cliente -> Factura (1 a muchos)
            modelBuilder.Entity<Models.Factura>()
                .HasOne(f => f.Cliente)
                .WithMany(c => c.Facturas)
                .HasForeignKey(f => f.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relación Factura -> DetalleFactura (1 a muchos)
            modelBuilder.Entity<DetalleFactura>()
                .HasOne(df => df.Factura)
                .WithMany(f => f.DetallesFactura)
                .HasForeignKey(df => df.FacturaId)
                .OnDelete(DeleteBehavior.Cascade);

            // Relación Producto -> DetalleFactura (1 a muchos)
            modelBuilder.Entity<DetalleFactura>()
                .HasOne(df => df.Producto)
                .WithMany(p => p.DetallesFactura)
                .HasForeignKey(df => df.ProductoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Índices para mejorar el rendimiento
            // Índice de Email comentado temporalmente debido a problema con nvarchar(max)
            // modelBuilder.Entity<Cliente>()
            //     .HasIndex(c => c.Email)
            //     .IsUnique();

            modelBuilder.Entity<Models.Factura>()
                .HasIndex(f => f.NumeroFactura)
                .IsUnique();

            modelBuilder.Entity<Producto>()
                .HasIndex(p => p.Nombre);

            // Configuración de precisión decimal
            modelBuilder.Entity<Producto>()
                .Property(p => p.Precio)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Models.Factura>()
                .Property(f => f.Subtotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Models.Factura>()
                .Property(f => f.Impuesto)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Models.Factura>()
                .Property(f => f.Total)
                .HasPrecision(18, 2);

            modelBuilder.Entity<DetalleFactura>()
                .Property(df => df.PrecioUnitario)
                .HasPrecision(18, 2);

            modelBuilder.Entity<DetalleFactura>()
                .Property(df => df.Subtotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<DetalleFactura>()
                .Property(df => df.Total)
                .HasPrecision(18, 2);
        }
    }
}