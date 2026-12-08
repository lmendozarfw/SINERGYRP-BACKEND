using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class SerieFolioConfiguracion : IEntityTypeConfiguration<SerieFolio>
{
    public void Configure(EntityTypeBuilder<SerieFolio> builder)
    {
        builder.ToTable("series-folios");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.IdUnidadNegocio).IsRequired();
        builder.Property(x => x.Serie).HasMaxLength(25).IsRequired();
        builder.Property(x => x.TipoDocumento).HasConversion<string>().IsRequired();

        builder.HasIndex(x => new { x.IdUnidadNegocio, x.TipoDocumento, x.Serie }).IsUnique();

        builder.HasOne(x => x.UnidadNegocio)
        .WithMany()
        .HasForeignKey(x => x.IdUnidadNegocio)
        .OnDelete(DeleteBehavior.Restrict);
    }
}