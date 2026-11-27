using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxc;

public class AplicacionCobroClienteConfiguracion : IEntityTypeConfiguration<AplicacionCobroCliente>
{
    public void Configure(EntityTypeBuilder<AplicacionCobroCliente> builder)
    {
        builder.ToTable("aplicaciones_cobro_cliente");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.MontoAplicado).HasPrecision(18, 4);

        builder.HasIndex(x => new { x.CobroClienteId, x.DocumentoCobroId }).IsUnique();

        builder.HasOne(x => x.DocumentoCobro)
            .WithMany()
            .HasForeignKey(x => x.DocumentoCobroId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}