using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Tesoreria;

public sealed class ImpuestoSatConfiguracion : IEntityTypeConfiguration<ImpuestoSat>
{
    public void Configure(EntityTypeBuilder<ImpuestoSat> builder)
    {
        builder.ToTable("catalogo_impuestos_sat");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Codigo).IsRequired().HasMaxLength(10);
        builder.Property(x => x.Nombre).IsRequired().HasMaxLength(50);
        builder.Property(x => x.AplicaRetencion).IsRequired();
        builder.Property(x => x.AplicaTraslado).IsRequired();
        builder.Property(x => x.Activo).IsRequired();
        builder.HasIndex(x => x.Codigo).IsUnique();
    }
}
