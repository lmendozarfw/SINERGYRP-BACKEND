using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxc;

public class ProgramacionCobroDetalleConfiguracion : IEntityTypeConfiguration<ProgramacionCobroDetalle>
{
    public void Configure(EntityTypeBuilder<ProgramacionCobroDetalle> builder)
    {
        builder.ToTable("programaciones_cobro_detalle");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.MontoProgramado).HasPrecision(18, 4);

        builder.HasIndex(x => new { x.ProgramacionCobroId, x.DocumentoCobroId }).IsUnique();

        builder.HasOne(x => x.DocumentoCobro)
            .WithMany()
            .HasForeignKey(x => x.DocumentoCobroId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}