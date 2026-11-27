using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxp;

public class ProgramacionPagoDetalleConfiguracion : IEntityTypeConfiguration<ProgramacionPagoDetalle>
{
    public void Configure(EntityTypeBuilder<ProgramacionPagoDetalle> builder)
    {
        builder.ToTable("programaciones_pago_detalle");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.MontoProgramado).HasPrecision(18, 4);

        builder.HasIndex(x => new { x.ProgramacionPagoId, x.FacturaProveedorId }).IsUnique();

        builder.HasOne(x => x.FacturaProveedor)
            .WithMany()
            .HasForeignKey(x => x.FacturaProveedorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}