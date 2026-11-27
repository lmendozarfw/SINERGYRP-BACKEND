using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxp;

public class RecepcionCompraPartidaConfiguracion : IEntityTypeConfiguration<RecepcionCompraPartida>
{
    public void Configure(EntityTypeBuilder<RecepcionCompraPartida> builder)
    {
        builder.ToTable("recepciones_compra_partidas");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.CantidadRecibida).HasPrecision(18, 4);

        builder.HasIndex(x => new { x.RecepcionCompraId, x.OrdenCompraPartidaId }).IsUnique();

        builder.HasOne(x => x.OrdenCompraPartida)
            .WithMany()
            .HasForeignKey(x => x.OrdenCompraPartidaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}