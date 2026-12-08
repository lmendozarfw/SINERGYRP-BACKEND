using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxp;

public class ProgramacionPagoConfiguracion : IEntityTypeConfiguration<ProgramacionPago>
{
    public void Configure(EntityTypeBuilder<ProgramacionPago> builder)
    {
        builder.ToTable("programaciones_pago");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Folio).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Estado).HasConversion<string>();
        builder.Property(x => x.MontoTotal).HasPrecision(18, 4);
        builder.Property(x => x.Observaciones).HasMaxLength(1000);
        builder.Property(x => x.FechaCreacion).IsRequired();

        builder.HasIndex(x => new { x.OrganizacionId, x.Folio }).IsUnique();

        builder.HasOne(x => x.Organizacion)
            .WithMany()
            .HasForeignKey(x => x.OrganizacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Detalles)
            .WithOne(x => x.ProgramacionPago)
            .HasForeignKey(x => x.ProgramacionPagoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}