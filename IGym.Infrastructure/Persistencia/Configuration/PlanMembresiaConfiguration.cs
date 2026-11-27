using IGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IGym.Infrastructure.Persistencia.Configuration;

public sealed class PlanMembresiaConfiguration : IEntityTypeConfiguration<PlanMembresia>
{
    public void Configure(EntityTypeBuilder<PlanMembresia> builder)
    {
        builder.ToTable("PlanesMembresia");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasIndex(p => p.Nombre).IsUnique();

        builder.OwnsOne(p => p.Precio, precio =>
        {
            precio.Property(d => d.Monto)
                .HasColumnName("Precio")
                .HasPrecision(18, 2)
                .IsRequired();

            precio.Property(d => d.Moneda)
                .HasColumnName("Moneda")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(p => p.DuracionDias).IsRequired();

        builder.Property(p => p.Activo).IsRequired();
    }
}
