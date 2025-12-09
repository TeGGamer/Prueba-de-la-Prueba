using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;

namespace TalentoPlus.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Empleado> Empleados { get; set; }
        public DbSet<Departamento> Departamentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de Empleado
            modelBuilder.Entity<Empleado>(entity =>
            {
                entity.HasKey(e => e.Documento);
                entity.Property(e => e.Salario).HasColumnType("decimal(18,2)");
                
                entity.HasOne(e => e.Departamento)
                      .WithMany(d => d.Empleados)
                      .HasForeignKey(e => e.DepartamentoId);
            });

            // Configuración de Departamento
            modelBuilder.Entity<Departamento>(entity =>
            {
                entity.HasKey(d => d.Id);
                entity.Property(d => d.Nombre).IsRequired();
            });
        }
    }
}
