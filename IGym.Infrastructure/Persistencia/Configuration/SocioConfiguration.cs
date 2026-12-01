using IGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IGym.Infrastructure.Persistencia.Configuration;

public sealed class SocioConfiguration : IEntityTypeConfiguration<Socio>
{
    public void Configure(EntityTypeBuilder<Socio> builder)
    {
        builder.ToTable("Socios");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.Documento)
            .IsRequired()
            .HasMaxLength(8);

        builder.HasIndex(s => s.Documento).IsUnique();

        builder.Property(s => s.Nombre)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Apellido)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(s => s.Telefono)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(s => s.FechaAlta).IsRequired();

        builder.Property(s => s.Activo).IsRequired();

        builder.Property(s => s.EsProfesor).IsRequired().HasDefaultValue(false);

        builder.OwnsOne(s => s.Email, email =>
        {
            email.Property(e => e.Valor)
                .HasColumnName("Email")
                .HasMaxLength(200);
        });

        builder.HasMany(s => s.Membresias)
            .WithOne(m => m.Socio)
            .HasForeignKey(m => m.SocioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Ingresos)
            .WithOne(i => i.Socio)
            .HasForeignKey(i => i.SocioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(s => s.Rutinas)
            .WithOne(r => r.Socio)
            .HasForeignKey(r => r.SocioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
