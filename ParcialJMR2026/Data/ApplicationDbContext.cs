using Microsoft.EntityFrameworkCore;
using ParcialJMR2026.Models;

namespace ParcialJMR2026.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Pregunta> Preguntas { get; set; }
        public DbSet<Respuesta> Respuestas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Pregunta>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Enunciado).IsRequired().HasMaxLength(500);
                entity.Property(p => p.Categoria).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Estado).IsRequired().HasMaxLength(50).HasDefaultValue("Sin Resolver");
            });

            modelBuilder.Entity<Respuesta>(entity =>
            {
                entity.HasKey(r => r.Id);
                entity.Property(r => r.Contenido).IsRequired().HasMaxLength(2000);
                entity.Property(r => r.FechaCreacion).HasDefaultValueSql("GETDATE()");

                entity.HasOne(r => r.Pregunta)
                    .WithMany(p => p.Respuestas)
                    .HasForeignKey(r => r.PreguntaId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
