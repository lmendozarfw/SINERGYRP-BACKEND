using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxp;

public class OrdenCompraPartidaConfiguracion : IEntityTypeConfiguration<OrdenCompraPartida>
{
    public void Configure(EntityTypeBuilder<OrdenCompraPartida> builder)
    {
        builder.ToTable("ordenes_compra_partidas");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.ClaveProducto).HasMaxLength(50);
        builder.Property(x => x.Descripcion).HasMaxLength(500).IsRequired();
        builder.Property(x => x.CantidadOrdenada).HasPrecision(18, 4);
        builder.Property(x => x.CantidadRecibida).HasPrecision(18, 4);
        builder.Property(x => x.PrecioUnitario).HasPrecision(18, 4);
        builder.Property(x => x.UnidadMedida).HasMaxLength(20).IsRequired();

        builder.HasIndex(x => new { x.OrdenCompraId, x.NumeroLinea }).IsUnique();
    }
}