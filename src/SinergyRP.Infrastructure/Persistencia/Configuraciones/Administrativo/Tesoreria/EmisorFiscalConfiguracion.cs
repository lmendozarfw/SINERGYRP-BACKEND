using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Tesoreria;

public sealed class EmisorFiscalConfiguracion : IEntityTypeConfiguration<EmisorFiscal>
{
    public void Configure(EntityTypeBuilder<EmisorFiscal> builder)
    {
        builder.ToTable("emisores_fiscales");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.IdOrganizacion).IsRequired();
        builder.Property(x => x.IdUnidadNegocio);
        builder.Property(x => x.Rfc).IsRequired();
        builder.Property(x => x.RazonSocial).IsRequired();
        builder.Property(x => x.IdRegimenFiscal).IsRequired();
        builder.Property(x => x.CodigoPostalExpedicion).IsRequired();
        builder.Property(x => x.Activo).IsRequired();

        builder.HasIndex(x => new { x.IdOrganizacion, x.Rfc }).IsUnique();

        builder.HasOne(x => x.Organizacion)
            .WithMany()
            .HasForeignKey(x => x.IdOrganizacion)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.UnidadNegocio)
            .WithMany()
            .HasForeignKey(x => x.IdUnidadNegocio)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.RegimenFiscal)
            .WithMany()
            .HasForeignKey(x => x.IdRegimenFiscal)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
