using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Tesoreria;

public sealed class UsoCfdiSatConfiguracion : IEntityTypeConfiguration<UsoCfdiSat>
{
    public void Configure(EntityTypeBuilder<UsoCfdiSat> builder)
    {
        builder.ToTable("usos_cfdi_sat");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Codigo).IsRequired();
        builder.Property(x => x.Descripcion).IsRequired();
        builder.Property(x => x.AplicaPersonaFisica).IsRequired();
        builder.Property(x => x.AplicaPersonaMoral).IsRequired();
        builder.Property(x => x.Activo).IsRequired();

        builder.HasIndex(x => x.Codigo).IsUnique();
    }
}
