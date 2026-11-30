using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Tesoreria;

public sealed class ProductoServicioSatConfiguracion : IEntityTypeConfiguration<ProductoServicioSat>
{
    public void Configure(EntityTypeBuilder<ProductoServicioSat> builder)
    {
        builder.ToTable("productos_servicios_sat");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Codigo).IsRequired();
        builder.Property(x => x.Descripcion).IsRequired();
        builder.Property(x => x.FechaInicioVigencia);
        builder.Property(x => x.FechaFinVigencia);
        builder.Property(x => x.Activo).IsRequired();

        builder.HasIndex(x => x.Codigo).IsUnique();
    }
}
