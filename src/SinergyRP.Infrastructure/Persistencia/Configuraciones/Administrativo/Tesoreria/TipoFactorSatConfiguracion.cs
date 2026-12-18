using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Tesoreria;

public sealed class TipoFactorSatConfiguracion : IEntityTypeConfiguration<TipoFactorSat>
{
    public void Configure(EntityTypeBuilder<TipoFactorSat> builder)
    {
        builder.ToTable("catalogo_tipos_factor_sat");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Codigo).IsRequired().HasMaxLength(20);
        builder.Property(x => x.Activo).IsRequired();
        builder.HasIndex(x => x.Codigo).IsUnique();
    }
}
