using IGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IGym.Infrastructure.Persistencia.Configuration;

public sealed class RutinaEjercicioConfiguration : IEntityTypeConfiguration<RutinaEjercicio>
{
    public void Configure(EntityTypeBuilder<RutinaEjercicio> builder)
    {
        builder.ToTable("RutinaEjercicios");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.EjercicioId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.Grupo)
            .HasMaxLength(50);

        builder.Property(e => e.Musculo)
            .HasMaxLength(80);

        builder.Property(e => e.Equipo)
            .HasMaxLength(80);

        builder.Property(e => e.GifUrl)
            .HasMaxLength(500);

        builder.Property(e => e.Peso)
            .HasPrecision(10, 2);

        builder.Property(e => e.Repeticiones)
            .IsRequired();

        builder.HasIndex(e => new { e.RutinaId, e.EjercicioId }).IsUnique();
    }
}
