using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Seguridad;

public class OrganizacionConfiguracion : IEntityTypeConfiguration<Organizacion>
{
    public void Configure(EntityTypeBuilder<Organizacion> builder)
    {
        builder.ToTable("organizaciones");

        builder
        .HasKey(x => x.Id);
        
        builder
        .Property(x => x.Id)
        .ValueGeneratedOnAdd();

        builder
        .Property(x => x.Codigo)
        .HasMaxLength(50)
        .IsRequired();

        builder
        .Property(x => x.Nombre)
        .HasMaxLength(200)
        .IsRequired();

        builder
        .Property(x => x.Activo)
        .IsRequired();

        builder
        .Property(x => x.FechaCreacion)
        .IsRequired();
        
        builder
        .Property(x => x.CreadoPorId);

        builder.HasIndex(x => x.Codigo).IsUnique();
    }
}
