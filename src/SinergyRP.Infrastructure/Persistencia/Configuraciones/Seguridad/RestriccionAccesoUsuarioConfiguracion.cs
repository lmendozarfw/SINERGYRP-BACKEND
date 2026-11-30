using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Seguridad;

public sealed class RestriccionAccesoUsuarioConfiguracion : IEntityTypeConfiguration<RestriccionAccesoUsuario>
{
    public void Configure(EntityTypeBuilder<RestriccionAccesoUsuario> builder)
    {
        builder.ToTable("restricciones_acceso_usuarios");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.RestriccionAccesoId).IsRequired();
        builder.Property(x => x.UsuarioId).IsRequired();

        builder.HasIndex(x => new { x.RestriccionAccesoId, x.UsuarioId }).IsUnique();

        builder.HasOne(x => x.RestriccionAcceso)
            .WithMany()
            .HasForeignKey(x => x.RestriccionAccesoId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Usuario)
            .WithMany()
            .HasForeignKey(x => x.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
