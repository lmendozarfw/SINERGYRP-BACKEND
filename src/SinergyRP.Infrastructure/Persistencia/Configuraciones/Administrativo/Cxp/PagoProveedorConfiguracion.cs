using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxp;

public class PagoProveedorConfiguracion : IEntityTypeConfiguration<PagoProveedor>
{
    public void Configure(EntityTypeBuilder<PagoProveedor> builder)
    {
        builder.ToTable("pagos_proveedor");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Folio).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Monto).HasPrecision(18, 4);
        builder.Property(x => x.ReferenciaBancaria).HasMaxLength(100);
        builder.Property(x => x.FechaCreacion).IsRequired();

        builder.HasIndex(x => new { x.OrganizacionId, x.Folio }).IsUnique();

        builder.HasOne(x => x.Organizacion)
            .WithMany()
            .HasForeignKey(x => x.OrganizacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Proveedor)
            .WithMany()
            .HasForeignKey(x => x.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ProgramacionPago)
            .WithMany()
            .HasForeignKey(x => x.ProgramacionPagoId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasMany(x => x.Aplicaciones)
            .WithOne(x => x.PagoProveedor)
            .HasForeignKey(x => x.PagoProveedorId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}