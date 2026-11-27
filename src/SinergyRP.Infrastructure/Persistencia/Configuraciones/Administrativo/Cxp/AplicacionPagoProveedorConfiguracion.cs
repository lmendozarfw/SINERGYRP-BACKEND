using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxp;

public class AplicacionPagoProveedorConfiguracion : IEntityTypeConfiguration<AplicacionPagoProveedor>
{
    public void Configure(EntityTypeBuilder<AplicacionPagoProveedor> builder)
    {
        builder.ToTable("aplicaciones_pago_proveedor");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.MontoAplicado).HasPrecision(18, 4);

        builder.HasIndex(x => new { x.PagoProveedorId, x.FacturaProveedorId }).IsUnique();

        builder.HasOne(x => x.FacturaProveedor)
            .WithMany()
            .HasForeignKey(x => x.FacturaProveedorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}