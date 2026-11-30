using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Seguridad;

public class TokenRenovacionConfiguracion : IEntityTypeConfiguration<TokenRenovacion>
{
    public void Configure(EntityTypeBuilder<TokenRenovacion> builder)
    {
        builder.ToTable("tokens_renovacion");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.TokenHash).HasMaxLength(128).IsRequired();
        builder.Property(x => x.FechaCreacion).IsRequired();
        builder.Property(x => x.FechaExpiracion).IsRequired();

        builder.HasIndex(x => x.TokenHash).IsUnique();

        builder.HasOne<Usuario>().WithMany()
            .HasForeignKey(x => x.UsuarioId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Organizacion>().WithMany()
            .HasForeignKey(x => x.OrganizacionId).OnDelete(DeleteBehavior.Cascade);
    }
}