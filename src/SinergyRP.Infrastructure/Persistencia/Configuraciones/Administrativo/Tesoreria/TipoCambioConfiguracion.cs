using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Tesoreria;

public sealed class TipoCambioConfiguracion : IEntityTypeConfiguration<TipoCambio>
{
    public void Configure(EntityTypeBuilder<TipoCambio> builder)
    {
        builder.ToTable("tipos_cambio");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.IdMonedaOrigen).IsRequired();
        builder.Property(x => x.IdMonedaDestino).IsRequired();
        builder.Property(x => x.IdOrganizacion).IsRequired();
        builder.Property(x => x.Fecha).IsRequired();
        builder.Property(x => x.Valor).HasColumnName("tipo_cambio").HasPrecision(19, 8).IsRequired();
        builder.Property(x => x.Fuente).HasMaxLength(100);

        builder.HasIndex(x => new { x.IdOrganizacion, x.IdMonedaOrigen, x.IdMonedaDestino, x.Fecha }).IsUnique();

        builder.HasOne(x => x.MonedaOrigen)
            .WithMany()
            .HasForeignKey(x => x.IdMonedaOrigen)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.MonedaDestino)
            .WithMany()
            .HasForeignKey(x => x.IdMonedaDestino)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasOne(x => x.Organizacion)
        .WithMany()
        .HasForeignKey(x => x.IdOrganizacion)
        .OnDelete(DeleteBehavior.Restrict);
    }
}
