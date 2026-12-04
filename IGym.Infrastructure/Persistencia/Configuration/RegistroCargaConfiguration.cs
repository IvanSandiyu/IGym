using IGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IGym.Infrastructure.Persistencia.Configuration;

public sealed class RegistroCargaConfiguration : IEntityTypeConfiguration<RegistroCarga>
{
    public void Configure(EntityTypeBuilder<RegistroCarga> builder)
    {
        builder.ToTable("RegistrosCarga");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.RutinaNombre)
            .HasMaxLength(60);

        builder.Property(r => r.EjercicioId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(r => r.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(r => r.Grupo)
            .HasMaxLength(50);

        builder.Property(r => r.Musculo)
            .HasMaxLength(80);

        builder.Property(r => r.Equipo)
            .HasMaxLength(80);

        builder.Property(r => r.Peso)
            .HasPrecision(10, 2);

        builder.Property(r => r.Repeticiones)
            .IsRequired();

        builder.Ignore(r => r.Volumen);

        // El historial es una foto del momento: conserva los identificadores y
        // los datos del ejercicio aunque luego se elimine la rutina o el ejercicio.
        builder.HasOne(r => r.Socio)
            .WithMany()
            .HasForeignKey(r => r.SocioId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(r => new { r.SocioId, r.FechaCreacion });
        builder.HasIndex(r => new { r.SocioId, r.EjercicioId, r.FechaCreacion });
    }
}
