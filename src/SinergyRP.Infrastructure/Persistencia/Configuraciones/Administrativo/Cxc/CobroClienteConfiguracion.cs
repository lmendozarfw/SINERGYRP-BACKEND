using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxc;

public class CobroClienteConfiguracion : IEntityTypeConfiguration<CobroCliente>
{
    public void Configure(EntityTypeBuilder<CobroCliente> builder)
    {
        builder.ToTable("cobros_cliente");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.Folio).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Monto).HasPrecision(18, 4);
        builder.Property(x => x.ReferenciaBancaria).HasMaxLength(100);
        builder.Property(x => x.ComplementoPagoUuid).HasMaxLength(36);
        builder.Property(x => x.FechaCreacion).IsRequired();

        builder.HasIndex(x => new { x.OrganizacionId, x.Folio }).IsUnique();

        builder.HasOne(x => x.Organizacion)
            .WithMany()
            .HasForeignKey(x => x.OrganizacionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Cliente)
            .WithMany()
            .HasForeignKey(x => x.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(x => x.Aplicaciones)
            .WithOne(x => x.CobroCliente)
            .HasForeignKey(x => x.CobroClienteId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}