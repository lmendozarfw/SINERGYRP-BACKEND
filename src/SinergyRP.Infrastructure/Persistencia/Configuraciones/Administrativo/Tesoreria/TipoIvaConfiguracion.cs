using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Tesoreria;

public sealed class TipoIvaConfiguracion : IEntityTypeConfiguration<TipoIva>
{
    public void Configure(EntityTypeBuilder<TipoIva> builder)
    {
        builder.ToTable("tipos_iva");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Codigo).IsRequired();
        builder.Property(x => x.Nombre).IsRequired();
        builder.Property(x => x.Tasa).HasPrecision(5, 2).IsRequired();
        builder.Property(x => x.Activo).IsRequired();

        builder.HasIndex(x => x.Codigo).IsUnique();
    }
}
