using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxp;

public class PagoRecurrenteConfiguracion : IEntityTypeConfiguration<PagoRecurrente>
{
    public void Configure(EntityTypeBuilder<PagoRecurrente> builder)
    {
        builder.ToTable("pagos_recurrentes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Concepto).HasMaxLength(300).IsRequired();
        builder.Property(x => x.MontoEstimado).HasPrecision(18, 4);
        builder.Property(x => x.FechaCreacion).IsRequired();

        builder.HasOne(x => x.Organizacion)
            .WithMany()
            .HasForeignKey(x => x.OrganizacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Proveedor)
            .WithMany()
            .HasForeignKey(x => x.ProveedorId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}