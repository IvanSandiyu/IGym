using IGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IGym.Infrastructure.Persistencia.Configuration;

public sealed class MembresiaConfiguration : IEntityTypeConfiguration<Membresia>
{
    public void Configure(EntityTypeBuilder<Membresia> builder)
    {
        builder.ToTable("Membresias");

        builder.HasKey(m => m.Id);

        builder.OwnsOne(m => m.Vigencia, vigencia =>
        {
            vigencia.Property(r => r.Inicio)
                .HasColumnName("VigenciaInicio")
                .IsRequired();

            vigencia.Property(r => r.Fin)
                .HasColumnName("VigenciaFin")
                .IsRequired();
        });

        builder.OwnsOne(m => m.PrecioPagado, precio =>
        {
            precio.Property(d => d.Monto)
                .HasColumnName("PrecioPagado")
                .HasPrecision(18, 2)
                .IsRequired();

            precio.Property(d => d.Moneda)
                .HasColumnName("Moneda")
                .HasMaxLength(3)
                .IsRequired();
        });

        builder.Property(m => m.Estado)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.HasOne(m => m.Plan)
            .WithMany()
            .HasForeignKey(m => m.PlanId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
