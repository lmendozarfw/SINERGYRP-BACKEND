using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxp;

public class ProveedorConfiguracion : IEntityTypeConfiguration<Proveedor>
{
    public void Configure(EntityTypeBuilder<Proveedor> builder)
    {
        builder.ToTable("proveedores");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.OrganizacionId).HasColumnName("id_organizacion").IsRequired();
        builder.Property(x => x.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Activo).IsRequired();
        builder.Property(x => x.FechaAlta).HasColumnName("fecha_alta").IsRequired();
        builder.Property(x => x.RazonSocial).HasMaxLength(250).IsRequired();
        builder.Property(x => x.NombreComercial).HasMaxLength(250);
        builder.Property(x => x.TipoPersona).HasMaxLength(20);
        builder.Property(x => x.Rfc).HasMaxLength(13);
        builder.Property(x => x.IdentificadorFiscalExtranjero).HasMaxLength(30);
        builder.Property(x => x.RegimenFiscalId).HasColumnName("id_regimen_fiscal").IsRequired();
        builder.Property(x => x.CuentaContable).HasMaxLength(20);
        builder.Property(x => x.DiasCredito).HasDefaultValue(0);
        builder.Property(x => x.LimiteCredito).HasPrecision(19, 4);
        builder.Property(x => x.MonedaPredeterminadaId).HasColumnName("id_moneda_predeterminada");
        builder.Property(x => x.FormaPagoPredeterminadaId).HasColumnName("id_forma_pago_predeterminada");
        builder.Property(x => x.MetodoPagoPredeterminadoId).HasColumnName("id_metodo_pago_predeterminado");
        builder.Property(x => x.EsPagoContrarrecibo).HasColumnName("es_pago_contrarecibo");
        builder.Property(x => x.Observaciones).HasColumnType("text");
        builder.Property(x => x.FechaCreacion).HasColumnName("creado_en").IsRequired();
        builder.Property(x => x.FechaActualizacion).HasColumnName("actualizado_en");

        builder.HasIndex(x => new { x.OrganizacionId, x.Codigo }).IsUnique();
        builder.HasIndex(x => new { x.OrganizacionId, x.Rfc });

        builder.HasOne(x => x.Organizacion).WithMany().HasForeignKey(x => x.OrganizacionId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.RegimenFiscal).WithMany().HasForeignKey(x => x.RegimenFiscalId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.MonedaPredeterminada).WithMany().HasForeignKey(x => x.MonedaPredeterminadaId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.FormaPagoPredeterminada).WithMany().HasForeignKey(x => x.FormaPagoPredeterminadaId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.MetodoPagoPredeterminado).WithMany().HasForeignKey(x => x.MetodoPagoPredeterminadoId).OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.UnidadesNegocio).WithOne(x => x.Proveedor).HasForeignKey(x => x.ProveedorId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.Domicilios).WithOne(x => x.Proveedor).HasForeignKey(x => x.ProveedorId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.Contactos).WithOne(x => x.Proveedor).HasForeignKey(x => x.ProveedorId).OnDelete(DeleteBehavior.Cascade);
        builder.HasMany(x => x.CuentasBancarias).WithOne(x => x.Proveedor).HasForeignKey(x => x.ProveedorId).OnDelete(DeleteBehavior.Cascade);
    }
}
