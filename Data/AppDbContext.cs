
using Microsoft.EntityFrameworkCore;
using SistemaRegistroEstudiantes.Modules.Estudiantes.Entities;
using SistemaRegistroEstudiantes.Modules.Carreras.Entities;


namespace SistemaRegistroEstudiantes.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Carrera> Carreras => Set<Carrera>();
    public DbSet<Estudiante> Estudiantes => Set<Estudiante>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Carrera>(entity =>
        {
            
            entity.HasKey(c => c.Id);

            entity.Property(c => c.Uuid)
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(c => c.Nombre)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(c => c.Codigo)
                .IsRequired()
                .HasMaxLength(20);

            entity.HasIndex(c => c.Codigo)
                .IsUnique();
    
        });

        
        modelBuilder.Entity<Estudiante>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Uuid)
                .HasDefaultValueSql("gen_random_uuid()");

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Apellido)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Matricula)
                .IsRequired()
                .HasMaxLength(30);

            entity.HasIndex(e => e.Matricula)
                .IsUnique();

            entity.Property(e => e.Edad)
                .IsRequired();

            entity.HasOne(e => e.Carrera)
                .WithMany(c => c.Estudiantes)
                .HasForeignKey(e => e.CarreraId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);   
                
                 
        });
    }
}
