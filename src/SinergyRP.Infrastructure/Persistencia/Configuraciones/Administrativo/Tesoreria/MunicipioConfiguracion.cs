using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Tesoreria;

public sealed class MunicipioConfiguracion : IEntityTypeConfiguration<Municipio>
{
    public void Configure(EntityTypeBuilder<Municipio> builder)
    {
        builder.ToTable("municipios");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Codigo).IsRequired();
        builder.Property(x => x.Nombre).IsRequired();
        builder.Property(x => x.IdEstado).IsRequired();

        builder.HasIndex(x => new {x.Id, x.IdEstado});

        builder.HasOne(x => x.Estado)
        .WithMany()
        .HasForeignKey(x => x.IdEstado)
        .OnDelete(DeleteBehavior.Restrict);
    }
}