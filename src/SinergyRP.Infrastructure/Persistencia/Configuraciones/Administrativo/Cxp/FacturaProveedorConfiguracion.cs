using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxp;

public class FacturaProveedorConfiguracion : IEntityTypeConfiguration<FacturaProveedor>
{
    public void Configure(EntityTypeBuilder<FacturaProveedor> builder)
    {
        builder.ToTable("facturas_proveedor");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Uuid).HasMaxLength(36).IsRequired();
        builder.Property(x => x.Serie).HasMaxLength(25);
        builder.Property(x => x.Folio).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Subtotal).HasPrecision(18, 4);
        builder.Property(x => x.Iva).HasPrecision(18, 4);
        builder.Property(x => x.Total).HasPrecision(18, 4);
        builder.Property(x => x.SaldoPendiente).HasPrecision(18, 4);
        builder.Property(x => x.Moneda).HasMaxLength(3).IsRequired();
        builder.Property(x => x.TipoCambio).HasPrecision(18, 6);
        builder.Property(x => x.RutaArchivoPdf).HasMaxLength(500);
        builder.Property(x => x.RutaArchivoXml).HasMaxLength(500);
        builder.Property(x => x.Estado).HasConversion<string>();
        builder.Property(x => x.FolioValeRecepcionParcial).HasMaxLength(50);
        builder.Property(x => x.UnidadNegocioId).HasColumnName("id_unidad_negocio");
        builder.Property(x => x.MonedaId).HasColumnName("id_moneda");
        builder.Property(x => x.Descuento).HasPrecision(19, 4);
        builder.Property(x => x.ImpuestosRetenidos).HasPrecision(19, 4);
        builder.Property(x => x.TotalMonedaBase).HasPrecision(19, 4);
        builder.Property(x => x.ReferenciaProveedor).HasMaxLength(100);
        builder.Property(x => x.RfcEmisorCfdi).HasMaxLength(13);
        builder.Property(x => x.RfcReceptorCfdi).HasMaxLength(13);
        builder.Property(x => x.EstadoValidacionCfdi).HasMaxLength(30);
        builder.Property(x => x.Origen).HasMaxLength(30);
        builder.Property(x => x.FechaCreacion).IsRequired();

        builder.HasIndex(x => new { x.OrganizacionId, x.Uuid }).IsUnique();

        builder.HasOne(x => x.Organizacion)
            .WithMany()
            .HasForeignKey(x => x.OrganizacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Proveedor)
            .WithMany()
            .HasForeignKey(x => x.ProveedorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.OrdenCompra)
            .WithMany()
            .HasForeignKey(x => x.OrdenCompraId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(x => x.RecepcionCompra)
            .WithMany()
            .HasForeignKey(x => x.RecepcionCompraId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}