using IGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IGym.Infrastructure.Persistencia.Configuration;

public sealed class RutinaConfiguration : IEntityTypeConfiguration<Rutina>
{
    public void Configure(EntityTypeBuilder<Rutina> builder)
    {
        builder.ToTable("Rutinas");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Nombre)
            .IsRequired()
            .HasMaxLength(60);

        builder.HasIndex(r => new { r.SocioId, r.Nombre }).IsUnique();

        builder.HasOne(r => r.Socio)
            .WithMany(s => s.Rutinas)
            .HasForeignKey(r => r.SocioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(r => r.Ejercicios)
            .WithOne(e => e.Rutina)
            .HasForeignKey(e => e.RutinaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
