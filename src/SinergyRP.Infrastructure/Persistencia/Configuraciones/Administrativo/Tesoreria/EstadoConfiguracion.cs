using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Tesoreria;

public sealed class EstadoConfiguracion : IEntityTypeConfiguration<Estado>
{
    public void Configure(EntityTypeBuilder<Estado> builder)
    {
        builder.ToTable("estados");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Codigo).IsRequired();
        builder.Property(x => x.Nombre).IsRequired();
        builder.Property(x => x.IdPais).IsRequired();

        builder.HasIndex(x => new {x.Id, x.IdPais});

        builder.HasOne(x => x.Pais)
        .WithMany()
        .HasForeignKey(x => x.IdPais)
        .OnDelete(DeleteBehavior.Restrict);
    }
}