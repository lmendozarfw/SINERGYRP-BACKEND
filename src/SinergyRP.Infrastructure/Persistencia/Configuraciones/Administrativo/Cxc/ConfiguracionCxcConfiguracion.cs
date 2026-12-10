using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxc;

public sealed class ConfiguracionCxcConfiguracion : IEntityTypeConfiguration<ConfiguracionCxc>
{
    public void Configure(EntityTypeBuilder<ConfiguracionCxc> builder)
    {
        builder.ToTable("configuraciones_cxc");
        builder.HasKey(x => x.Id).HasName("pk_configuraciones_cxc");
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.OrganizacionId).HasColumnName("id_organizacion");
        builder.Property(x => x.LimiteCreditoPredeterminado).HasPrecision(19, 4);
        builder.Property(x => x.MonedaId).HasColumnName("id_moneda");
        builder.Property(x => x.FormaPagoSatId).HasColumnName("id_forma_pago_sat");
        builder.Property(x => x.MetodoPagoSatId).HasColumnName("id_metodo_pago_sat");
        builder.Property(x => x.UsoCfdiSatId).HasColumnName("id_uso_cfdi_sat");
        builder.Property(x => x.CuentaContableClientes).HasMaxLength(20);
        builder.Property(x => x.CuentaContableIngresos).HasMaxLength(20);
        builder.Property(x => x.CuentaContableBancos).HasMaxLength(20);
        builder.Property(x => x.FechaCreacion).HasColumnName("creado_en");
        builder.Property(x => x.FechaActualizacion).HasColumnName("actualizado_en");

        builder.HasIndex(x => x.OrganizacionId).IsUnique().HasDatabaseName("ix_configuraciones_cxc_organizacion_id");
        builder.HasIndex(x => x.MonedaId).HasDatabaseName("ix_configuraciones_cxc_id_moneda");
        builder.HasIndex(x => x.FormaPagoSatId).HasDatabaseName("ix_configuraciones_cxc_id_forma_pago_sat");
        builder.HasIndex(x => x.MetodoPagoSatId).HasDatabaseName("ix_configuraciones_cxc_id_metodo_pago_sat");
        builder.HasIndex(x => x.UsoCfdiSatId).HasDatabaseName("ix_configuraciones_cxc_id_uso_cfdi_sat");

        builder.HasOne(x => x.Organizacion).WithMany().HasForeignKey(x => x.OrganizacionId).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_configuraciones_cxc_organizaciones_organizacion_id");
        builder.HasOne<Moneda>().WithMany().HasForeignKey(x => x.MonedaId).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_configuraciones_cxc_monedas_id_moneda");
        builder.HasOne<FormaPagoSat>().WithMany().HasForeignKey(x => x.FormaPagoSatId).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_configuraciones_cxc_formas_pago_sat_id_forma_pago_sat");
        builder.HasOne<MetodoPagoSat>().WithMany().HasForeignKey(x => x.MetodoPagoSatId).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_configuraciones_cxc_metodos_pago_sat_id_metodo_pago_sat");
        builder.HasOne<UsoCfdiSat>().WithMany().HasForeignKey(x => x.UsoCfdiSatId).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_configuraciones_cxc_usos_cfdi_sat_id_uso_cfdi_sat");
    }
}
