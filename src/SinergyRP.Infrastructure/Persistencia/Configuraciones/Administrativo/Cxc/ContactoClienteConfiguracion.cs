using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxc;

public sealed class ContactoClienteConfiguracion : IEntityTypeConfiguration<ContactoCliente>
{
    public void Configure(EntityTypeBuilder<ContactoCliente> builder)
    {
        builder.ToTable("contactos_cliente");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.ClienteId).HasColumnName("id_cliente").IsRequired();
        builder.Property(x => x.Nombre).IsRequired();
        builder.Property(x => x.EsPrincipal).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.Activo).IsRequired().HasDefaultValue(true);

        builder.HasIndex(x => x.ClienteId);

        builder.HasOne(x => x.Cliente)
            .WithMany(x => x.Contactos)
            .HasForeignKey(x => x.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
