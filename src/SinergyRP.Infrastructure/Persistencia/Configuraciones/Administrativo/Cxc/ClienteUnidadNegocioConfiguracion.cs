using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxc;

public sealed class ClienteUnidadNegocioConfiguracion : IEntityTypeConfiguration<ClienteUnidadNegocio>
{
    public void Configure(EntityTypeBuilder<ClienteUnidadNegocio> builder)
    {
        builder.ToTable("clientes_unidades_negocio");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.ClienteId).HasColumnName("id_cliente").IsRequired();
        builder.Property(x => x.UnidadNegocioId).HasColumnName("id_unidad_negocio").IsRequired();
        builder.Property(x => x.EsPrincipal).IsRequired().HasDefaultValue(false);
        builder.Property(x => x.FechaInicio);
        builder.Property(x => x.FechaFin);

        builder.HasIndex(x => new { x.ClienteId, x.UnidadNegocioId }).IsUnique();

        builder.HasOne(x => x.Cliente)
            .WithMany(x => x.UnidadesNegocio)
            .HasForeignKey(x => x.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.UnidadNegocio)
            .WithMany()
            .HasForeignKey(x => x.UnidadNegocioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
