using Microsoft.EntityFrameworkCore;
using CRM_API.Models;

namespace CRM_API.Data
{
    public class CRMDBContext : DbContext
    {
        public CRMDBContext(DbContextOptions<CRMDBContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<ClienteServicio> ClienteServicios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configurar la clave compuesta para la tabla intermedia
            modelBuilder.Entity<ClienteServicio>()
                .HasKey(cs => new { cs.ClienteId, cs.ServicioId });

            // Configurar las relaciones
            modelBuilder.Entity<ClienteServicio>()
                .HasOne(cs => cs.Cliente)
                .WithMany(c => c.ClienteServicios)
                .HasForeignKey(cs => cs.ClienteId);

            modelBuilder.Entity<ClienteServicio>()
                .HasOne(cs => cs.Servicio)
                .WithMany(s => s.ClienteServicios)
                .HasForeignKey(cs => cs.ServicioId);
        }
    }
}