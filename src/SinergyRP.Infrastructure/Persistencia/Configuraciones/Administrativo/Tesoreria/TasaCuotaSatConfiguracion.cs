using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Tesoreria;

public sealed class TasaCuotaSatConfiguracion : IEntityTypeConfiguration<TasaCuotaSat>
{
    public void Configure(EntityTypeBuilder<TasaCuotaSat> builder)
    {
        builder.ToTable("catalogo_tasas_cuotas_sat");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Tipo).IsRequired().HasMaxLength(10);
        builder.Property(x => x.ValorMinimo).HasPrecision(18, 6);
        builder.Property(x => x.ValorMaximo).HasPrecision(18, 6);
        builder.Property(x => x.AplicaTraslado).IsRequired();
        builder.Property(x => x.AplicaRetencion).IsRequired();
        builder.Property(x => x.Activo).IsRequired();

        builder.HasOne(x => x.ImpuestoSat)
            .WithMany()
            .HasForeignKey(x => x.ImpuestoSatId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.TipoFactorSat)
            .WithMany()
            .HasForeignKey(x => x.TipoFactorSatId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.Tipo, x.ValorMinimo, x.ValorMaximo, x.ImpuestoSatId, x.TipoFactorSatId, x.AplicaTraslado, x.AplicaRetencion })
            .IsUnique();
    }
}
