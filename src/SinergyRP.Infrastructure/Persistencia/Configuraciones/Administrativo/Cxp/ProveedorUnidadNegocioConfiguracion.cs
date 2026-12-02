using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxp;

public sealed class ProveedorUnidadNegocioConfiguracion : IEntityTypeConfiguration<ProveedorUnidadNegocio>
{
    public void Configure(EntityTypeBuilder<ProveedorUnidadNegocio> builder)
    {
        builder.ToTable("proveedores_unidades_negocio");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.ProveedorId).HasColumnName("id_proveedor").IsRequired();
        builder.Property(x => x.UnidadNegocioId).HasColumnName("id_unidad_negocio").IsRequired();
        builder.Property(x => x.EsPrincipal).HasDefaultValue(false);
        builder.HasIndex(x => new { x.ProveedorId, x.UnidadNegocioId }).IsUnique();
        builder.HasOne(x => x.UnidadNegocio).WithMany().HasForeignKey(x => x.UnidadNegocioId).OnDelete(DeleteBehavior.Restrict);
    }
}
