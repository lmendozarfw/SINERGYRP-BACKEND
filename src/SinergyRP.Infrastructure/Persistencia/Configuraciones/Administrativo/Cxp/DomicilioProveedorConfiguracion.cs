using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxp;

public sealed class DomicilioProveedorConfiguracion : IEntityTypeConfiguration<DomicilioProveedor>
{
    public void Configure(EntityTypeBuilder<DomicilioProveedor> builder)
    {
        builder.ToTable("domicilios_proveedor");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.ProveedorId).HasColumnName("id_proveedor").IsRequired();
        builder.Property(x => x.TipoDomicilio).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Calle).HasMaxLength(200).IsRequired();
        builder.Property(x => x.NumeroExterior).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Colonia).HasMaxLength(150).IsRequired();
        builder.Property(x => x.CodigoPostal).HasMaxLength(10).IsRequired();
        builder.Property(x => x.Localidad).HasMaxLength(150).IsRequired();
        builder.Property(x => x.MunicipioId).HasColumnName("id_municipio").IsRequired();
        builder.Property(x => x.EsPrincipal).HasDefaultValue(false);
        builder.Property(x => x.Activo).HasDefaultValue(true);
        builder.HasIndex(x => x.ProveedorId);
        builder.HasOne(x => x.Municipio).WithMany().HasForeignKey(x => x.MunicipioId).OnDelete(DeleteBehavior.Restrict);
    }
}
