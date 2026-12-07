using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Seguridad;

public sealed class UnidadNegocioConfiguracion : IEntityTypeConfiguration<UnidadNegocio>
{
    public void Configure(EntityTypeBuilder<UnidadNegocio> builder)
    {
        builder.ToTable("unidades_negocio");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.IdOrganizacion).IsRequired();
        builder.Property(x => x.Codigo).IsRequired();
        builder.Property(x => x.Nombre).IsRequired();
        builder.Property(x => x.Activo).IsRequired();

        builder.HasIndex(x => new {x.Codigo, x.IdOrganizacion}).IsUnique();
    }
}