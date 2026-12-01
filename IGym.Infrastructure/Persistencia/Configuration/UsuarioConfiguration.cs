using IGym.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IGym.Infrastructure.Persistencia.Configuration;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(u => u.Id);

        builder.Property(u => u.NombreUsuario)
            .IsRequired()
            .HasMaxLength(50);

        builder.HasIndex(u => u.NombreUsuario).IsUnique();

        builder.Property(u => u.NombreCompleto)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(u => u.PasswordHash)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(u => u.Rol)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        builder.Property(u => u.Activo).IsRequired();

        builder.Property(u => u.DebeCambiarPassword)
            .IsRequired()
            .HasDefaultValue(false);

        builder.HasOne(u => u.Socio)
            .WithOne()
            .HasForeignKey<Usuario>(u => u.SocioId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(u => u.SocioId)
            .IsUnique()
            .HasFilter("[SocioId] IS NOT NULL");
    }
}
