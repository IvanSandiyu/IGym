using IGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IGym.Infrastructure.Persistencia.Configuration;

public sealed class PagoConfiguration : IEntityTypeConfiguration<Pago>
{
    public void Configure(EntityTypeBuilder<Pago> builder)
    {
        builder.ToTable("Pagos");

        builder.HasKey(p => p.Id);

        builder.OwnsOne(p => p.Monto, monto =>
        {
            monto.Property(d => d.Monto)
                .HasColumnName("Monto")
                .HasPrecision(18, 2)
                .IsRequired();

            monto.Property(d => d.Moneda)
                .HasColumnName("Moneda")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(p => p.MedioPago)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(p => p.FechaPago).IsRequired();

        builder.Property(p => p.Observaciones).HasMaxLength(500);

        builder.Property(p => p.Anulado).IsRequired().HasDefaultValue(false);

        builder.Property(p => p.FechaAnulacionUtc);

        builder.Property(p => p.MotivoAnulacion).HasMaxLength(500);

        builder.Ignore(p => p.NumeroRecibo);

        builder.HasOne(p => p.Socio)
            .WithMany()
            .HasForeignKey(p => p.SocioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(p => p.Membresia)
            .WithOne()
            .HasForeignKey<Pago>(p => p.MembresiaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(p => p.MembresiaId).IsUnique();
        builder.HasIndex(p => p.FechaPago);
    }
}
