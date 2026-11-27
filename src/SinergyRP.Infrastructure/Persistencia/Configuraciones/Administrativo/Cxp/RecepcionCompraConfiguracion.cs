using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxp;

public class RecepcionCompraConfiguracion : IEntityTypeConfiguration<RecepcionCompra>
{
    public void Configure(EntityTypeBuilder<RecepcionCompra> builder)
    {
        builder.ToTable("recepciones_compra");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Folio).HasMaxLength(50).IsRequired();
        builder.Property(x => x.ProgramaEntrega).HasMaxLength(100);
        builder.Property(x => x.Observaciones).HasMaxLength(1000);
        builder.Property(x => x.FechaCreacion).IsRequired();

        builder.HasIndex(x => new { x.OrdenCompraId, x.Folio }).IsUnique();

        builder.HasOne(x => x.OrdenCompra)
            .WithMany()
            .HasForeignKey(x => x.OrdenCompraId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Partidas)
            .WithOne(x => x.RecepcionCompra)
            .HasForeignKey(x => x.RecepcionCompraId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}