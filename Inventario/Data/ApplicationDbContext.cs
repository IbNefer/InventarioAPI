using Inventario.Models;
using InventarioAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace Inventario.Data
{
    public class ApplicationDbContext: DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Productos>()
                .HasKey(p => p.IdProducto);

            
            modelBuilder.Entity<TipoTransaccion>().HasData(
                new TipoTransaccion { Id = 1, Nombre = "Entrada" },
                new TipoTransaccion { Id = 2, Nombre = "Salida" }
            );

            modelBuilder.Entity<MovimientosInventario>(entity =>
            {
                entity.ToTable("MovimientosInventario");
                entity.HasKey(m => m.Id);

                entity.HasOne(m => m.Producto)
                      .WithMany()
                      .HasForeignKey(m => m.ProductoId)
                      .OnDelete(DeleteBehavior.Restrict);
            });


            modelBuilder.Entity<InventarioProducto>(entity =>
            {
                entity.ToTable("InventarioProducto");
                entity.HasKey(i => i.Id);
                entity.HasOne(i => i.Producto)
                    .WithMany() 
                    .HasForeignKey(i => i.ProductoId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_InventarioProducto_Producto");

                entity.Property(i => i.Existencia)
                    .IsRequired()
                    .HasMaxLength(50);

                entity.Property(i => i.UltimaActualizacion)
                    .IsRequired();
            });


            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Productos> Producto { get; set; }
        public DbSet<Transaccion> Transacciones { get; set; }
        public DbSet<TipoTransaccion> TipoTransacciones { get; set; }
        public DbSet<InventarioProducto> Inventarios { get; set; }
        public DbSet<MovimientosInventario> MovimientosInventarios { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
    }
}
