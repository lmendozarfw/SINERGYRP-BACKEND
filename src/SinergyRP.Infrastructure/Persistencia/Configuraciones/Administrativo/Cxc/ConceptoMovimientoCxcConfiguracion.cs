using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxc;

public sealed class ConceptoMovimientoCxcConfiguracion : IEntityTypeConfiguration<ConceptoMovimientoCxc>
{
    public void Configure(EntityTypeBuilder<ConceptoMovimientoCxc> builder)
    {
        builder.ToTable("conceptos_movimiento_cxc");
        builder.HasKey(x => x.Id).HasName("pk_conceptos_movimiento_cxc");
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.OrganizacionId).HasColumnName("id_organizacion");
        builder.Property(x => x.Codigo).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Nombre).HasMaxLength(120).IsRequired();
        builder.Property(x => x.Descripcion).HasMaxLength(300);
        builder.Property(x => x.CuentaContable).HasMaxLength(20);
        builder.Property(x => x.FechaCreacion).HasColumnName("creado_en");
        builder.Property(x => x.FechaActualizacion).HasColumnName("actualizado_en");

        builder.HasIndex(x => new { x.OrganizacionId, x.Codigo })
            .IsUnique()
            .HasDatabaseName("ix_conceptos_movimiento_cxc_id_organizacion_codigo")
            .HasFilter("fecha_eliminacion IS NULL");

        builder.HasOne<Organizacion>().WithMany().HasForeignKey(x => x.OrganizacionId).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_conceptos_movimiento_cxc_organizaciones_id_organizacion");
    }
}
