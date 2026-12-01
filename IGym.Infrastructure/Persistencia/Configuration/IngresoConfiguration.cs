using IGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IGym.Infrastructure.Persistencia.Configuration;

public sealed class IngresoConfiguration : IEntityTypeConfiguration<Ingreso>
{
    public void Configure(EntityTypeBuilder<Ingreso> builder)
    {
        builder.ToTable("Ingresos");

        builder.HasKey(i => i.Id);

        builder.Property(i => i.DocumentoIngresado)
            .HasMaxLength(8);

        builder.Property(i => i.FechaHora).IsRequired();

        builder.Property(i => i.Autorizado).IsRequired();

        builder.Property(i => i.MotivoRechazo)
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.HasOne(i => i.Socio)
            .WithMany(s => s.Ingresos)
            .HasForeignKey(i => i.SocioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(i => i.Membresia)
            .WithMany()
            .HasForeignKey(i => i.MembresiaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(i => i.FechaHora);

        builder.HasIndex(i => new { i.SocioId, i.Autorizado, i.FechaHora });
    }
}
