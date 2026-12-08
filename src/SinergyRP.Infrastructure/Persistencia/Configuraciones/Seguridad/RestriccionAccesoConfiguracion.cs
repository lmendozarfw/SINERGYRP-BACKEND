using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Seguridad;

public sealed class RestriccionAccesoConfiguracion : IEntityTypeConfiguration<RestriccionAcceso>
{
    public void Configure(EntityTypeBuilder<RestriccionAcceso> builder)
    {
        builder.ToTable("restricciones_acceso");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Estado).HasConversion<string>();
        builder.Property(x => x.Alcance).HasConversion<string>();
    }
}
