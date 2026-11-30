using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Tesoreria;

public sealed class FormaPagoSatConfiguracion : IEntityTypeConfiguration<FormaPagoSat>
{
    public void Configure(EntityTypeBuilder<FormaPagoSat> builder)
    {
        builder.ToTable("formas_pago_sat");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Codigo).IsRequired();
        builder.Property(x => x.Descripcion).IsRequired();
        builder.Property(x => x.Activo).IsRequired();

        builder.HasIndex(x => x.Id);
    }
}