using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxc;

public class DocumentoCobroConfiguracion : IEntityTypeConfiguration<DocumentoCobro>
{
    public void Configure(EntityTypeBuilder<DocumentoCobro> builder)
    {
        builder.ToTable("documentos_cobro");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.TipoDocumento).HasConversion<string>();
        builder.Property(x => x.Uuid).HasMaxLength(36).IsRequired();
        builder.Property(x => x.Serie).HasMaxLength(25);
        builder.Property(x => x.Folio).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Subtotal).HasPrecision(18, 4);
        builder.Property(x => x.Iva).HasPrecision(18, 4);
        builder.Property(x => x.Total).HasPrecision(18, 4);
        builder.Property(x => x.SaldoPendiente).HasPrecision(18, 4);
        builder.Property(x => x.Moneda).HasMaxLength(3).IsRequired();
        builder.Property(x => x.UnidadNegocioId).HasColumnName("id_unidad_negocio");
        builder.Property(x => x.EmisorFiscalId).HasColumnName("id_emisor_fiscal");
        builder.Property(x => x.MonedaId).HasColumnName("id_moneda");
        builder.Property(x => x.Descuento).HasPrecision(19, 4);
        builder.Property(x => x.ImpuestosTrasladados).HasPrecision(19, 4);
        builder.Property(x => x.ImpuestosRetenidos).HasPrecision(19, 4);
        builder.Property(x => x.TotalMonedaBase).HasPrecision(19, 4);
        builder.Property(x => x.FormaPagoSatId).HasColumnName("id_forma_pago_sat");
        builder.Property(x => x.MetodoPagoSatId).HasColumnName("id_metodo_pago_sat");
        builder.Property(x => x.UsoCfdiSatId).HasColumnName("id_uso_cfdi_sat");
        builder.Property(x => x.Exportacion).HasMaxLength(2);
        builder.Property(x => x.LugarExpedicion).HasMaxLength(5);
        builder.Property(x => x.Origen).HasMaxLength(50);
        builder.Property(x => x.Estado).HasConversion<string>();
        builder.Property(x => x.RutaArchivoPdf).HasMaxLength(500);
        builder.Property(x => x.RutaArchivoXml).HasMaxLength(500);
        builder.Property(x => x.FechaCreacion).IsRequired();

        builder.HasIndex(x => new { x.OrganizacionId, x.Uuid }).IsUnique();

        builder.HasOne(x => x.Organizacion)
            .WithMany()
            .HasForeignKey(x => x.OrganizacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Cliente)
            .WithMany()
            .HasForeignKey(x => x.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}