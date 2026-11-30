using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxc;

public class ClienteConfiguracion : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("clientes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.OrganizacionId).HasColumnName("id_organizacion").IsRequired();
        builder.Property(x => x.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(x => x.RazonSocial).HasMaxLength(250).IsRequired();
        builder.Property(x => x.NombreComercial).HasMaxLength(250);
        builder.Property(x => x.TipoPersona).HasMaxLength(20);
        builder.Property(x => x.Rfc).HasMaxLength(13);
        builder.Property(x => x.IdentificadorFiscalExtranjero).HasMaxLength(30);

        builder.Property(x => x.RegimenFiscalId).HasColumnName("id_regimen_fiscal").IsRequired();
        builder.Property(x => x.TipoIvaId).HasColumnName("id_tipo_iva").IsRequired();
        builder.Property(x => x.CuentaContable).HasMaxLength(20);
        builder.Property(x => x.UsoCfdiPredeterminadoId).HasColumnName("id_uso_cfdi_predeterminado");
        builder.Property(x => x.FormaPagoPredeterminadaId).HasColumnName("id_forma_pago_predeterminada");
        builder.Property(x => x.MetodoPagoPredeterminadoId).HasColumnName("id_metodo_pago_predeterminado");

        builder.Property(x => x.LimiteCredito).HasPrecision(19, 4);
        builder.Property(x => x.DiasCredito);
        builder.Property(x => x.Observaciones).HasColumnType("text");

        builder.Property(x => x.Activo).IsRequired();
        builder.Property(x => x.FechaCreacion).HasColumnName("creado_en").IsRequired();
        builder.Property(x => x.FechaActualizacion).HasColumnName("actualizado_en");

        builder.HasIndex(x => new { x.OrganizacionId, x.Codigo }).IsUnique();
        builder.HasIndex(x => new { x.OrganizacionId, x.Rfc });

        builder.HasOne(x => x.Organizacion)
            .WithMany()
            .HasForeignKey(x => x.OrganizacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.RegimenFiscal)
            .WithMany()
            .HasForeignKey(x => x.RegimenFiscalId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.UsoCfdiPredeterminado)
            .WithMany()
            .HasForeignKey(x => x.UsoCfdiPredeterminadoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.FormaPagoPredeterminada)
            .WithMany()
            .HasForeignKey(x => x.FormaPagoPredeterminadaId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.MetodoPagoPredeterminado)
            .WithMany()
            .HasForeignKey(x => x.MetodoPagoPredeterminadoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
