using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxc;

public sealed class DomicilioClienteConfiguracion : IEntityTypeConfiguration<DomicilioCliente>
{
    public void Configure(EntityTypeBuilder<DomicilioCliente> builder)
    {
        builder.ToTable("domicilios_cliente");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.ClienteId).HasColumnName("id_cliente").IsRequired();
        builder.Property(x => x.TipoDomicilio).IsRequired();
        builder.Property(x => x.Calle).IsRequired();
        builder.Property(x => x.NumeroExterior).IsRequired();
        builder.Property(x => x.Colonia).IsRequired();
        builder.Property(x => x.CodigoPostal).IsRequired();
        builder.Property(x => x.Localidad).IsRequired();
        builder.Property(x => x.MunicipioId).HasColumnName("id_municipio").IsRequired();
        builder.Property(x => x.EsPrincipal).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.Activo).IsRequired().HasDefaultValue(true);

        builder.HasIndex(x => x.ClienteId);

        builder.HasOne(x => x.Cliente)
            .WithMany(x => x.Domicilios)
            .HasForeignKey(x => x.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Municipio)
            .WithMany()
            .HasForeignKey(x => x.MunicipioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
