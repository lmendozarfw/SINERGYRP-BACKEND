using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Tesoreria;

public sealed class UnidadMedidaSatConfiguracion : IEntityTypeConfiguration<UnidadMedidaSat>
{
    public void Configure(EntityTypeBuilder<UnidadMedidaSat> builder)
    {
        builder.ToTable("unidades_medida_sat");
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
