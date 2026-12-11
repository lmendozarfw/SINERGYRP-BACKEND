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

        builder.Property(x => x.ClienteId).IsRequired();
        builder.Property(x => x.TipoDomicilio).IsRequired();
        builder.Property(x => x.Calle).IsRequired();
        builder.Property(x => x.NumeroExterior).IsRequired();
        builder.Property(x => x.Colonia).IsRequired();
        builder.Property(x => x.CodigoPostal).IsRequired();
        builder.Property(x => x.PaisId).IsRequired();
        builder.Property(x => x.EstadoId).IsRequired();
        builder.Property(x => x.MunicipioId).IsRequired();
        builder.Property(x => x.EsPrincipal).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.Activo).IsRequired().HasDefaultValue(true);

        builder.HasIndex(x => x.ClienteId);

        builder.HasOne(x => x.Cliente)
            .WithMany(x => x.Domicilios)
            .HasForeignKey(x => x.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Pais)
            .WithMany()
            .HasForeignKey(x => x.PaisId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Estado)
            .WithMany()
            .HasForeignKey(x => x.EstadoId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(x => x.Municipio)
            .WithMany()
            .HasForeignKey(x => x.MunicipioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
