using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxp;

public sealed class ContactoProveedorConfiguracion : IEntityTypeConfiguration<ContactoProveedor>
{
    public void Configure(EntityTypeBuilder<ContactoProveedor> builder)
    {
        builder.ToTable("contactos_proveedor");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.ProveedorId).HasColumnName("id_proveedor").IsRequired();
        builder.Property(x => x.Nombre).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Puesto).HasMaxLength(100);
        builder.Property(x => x.TipoContacto).HasMaxLength(30);
        builder.Property(x => x.Telefono).HasMaxLength(50);
        builder.Property(x => x.Email).HasMaxLength(254);
        builder.Property(x => x.EsPrincipal).HasDefaultValue(false);
        builder.Property(x => x.Activo).HasDefaultValue(true);
        builder.HasIndex(x => x.ProveedorId);
    }
}
