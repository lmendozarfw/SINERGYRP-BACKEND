using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class SesionConfiguracion : IEntityTypeConfiguration<Sesion>
{
    public void Configure(EntityTypeBuilder<Sesion> builder)
    {
        builder.ToTable("sesiones");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).IsRequired().ValueGeneratedNever();
        builder.Property(x => x.IdUsuario).IsRequired();
        builder.Property(x => x.IdOrganizacion).IsRequired();
        builder.Property(x => x.FechaCreacion).IsRequired();
        builder.Property(x => x.FechaExpiracion).IsRequired();
        builder.Property(x => x.TokenRenovacionHash).IsRequired();

        builder.HasIndex(x => x.TokenRenovacionHash);

        builder.HasOne(x => x.Usuario)
        .WithMany()
        .HasForeignKey(x => x.IdUsuario)
        .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Organizacion)
        .WithMany()
        .HasForeignKey(x => x.IdOrganizacion)
        .OnDelete(DeleteBehavior.Restrict);
    }
}