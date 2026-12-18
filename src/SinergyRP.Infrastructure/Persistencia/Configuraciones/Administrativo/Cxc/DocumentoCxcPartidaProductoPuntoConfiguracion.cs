using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxc;

public sealed class DocumentoCxcPartidaProductoPuntoConfiguracion : IEntityTypeConfiguration<DocumentoCxcPartidaProductoPunto>
{
    public void Configure(EntityTypeBuilder<DocumentoCxcPartidaProductoPunto> builder)
    {
        builder.ToTable("documentos_cxc_partida_producto_puntos");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.IdUnidadNegocio).HasColumnName("id_unidad_negocio").IsRequired();
        builder.Property(x => x.IdDocumentoCxcPartida).HasColumnName("id_documento_cxc_partida").IsRequired();
        builder.Property(x => x.IdArticulo).HasColumnName("id_articulo").IsRequired();
        builder.Property(x => x.Punto).IsRequired();

        builder.HasIndex(x => x.IdDocumentoCxcPartida);
        builder.HasIndex(x => new { x.IdDocumentoCxcPartida, x.IdArticulo, x.Punto }).IsUnique();

        builder.HasOne<UnidadNegocio>()
            .WithMany()
            .HasForeignKey(x => x.IdUnidadNegocio)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
