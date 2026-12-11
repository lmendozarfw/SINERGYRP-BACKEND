using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxc;

public sealed class ClasificacionClienteConfiguracion : IEntityTypeConfiguration<ClasificacionCliente>
{
    public void Configure(EntityTypeBuilder<ClasificacionCliente> builder)
    {
        builder.ToTable("clasificaciones_cliente");
        builder.HasKey(x => x.Id).HasName("pk_clasificaciones_cliente");
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.OrganizacionId).HasColumnName("id_organizacion");
        builder.Property(x => x.Codigo).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Descripcion).HasMaxLength(150).IsRequired();
        builder.Property(x => x.FechaCreacion).HasColumnName("creado_en");
        builder.Property(x => x.FechaActualizacion).HasColumnName("actualizado_en");

        builder.HasIndex(x => new { x.OrganizacionId, x.Codigo })
            .IsUnique()
            .HasDatabaseName("ix_clasificaciones_cliente_id_organizacion_codigo");

        builder.HasOne<Organizacion>().WithMany().HasForeignKey(x => x.OrganizacionId).OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("fk_clasificaciones_cliente_organizaciones_id_organizacion");
    }
}
