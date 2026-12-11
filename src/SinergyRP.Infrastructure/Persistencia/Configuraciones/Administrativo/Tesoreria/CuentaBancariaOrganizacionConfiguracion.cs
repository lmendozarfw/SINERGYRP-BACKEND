using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;
using SinergyRP.Domain.Entidades.Seguridad;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Tesoreria;

public sealed class CuentaBancariaOrganizacionConfiguracion : IEntityTypeConfiguration<CuentaBancariaOrganizacion>
{
    public void Configure(EntityTypeBuilder<CuentaBancariaOrganizacion> builder)
    {
        builder.ToTable("cuentas_bancarias_organizacion");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.Codigo).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Banco).HasMaxLength(150).IsRequired();
        builder.Property(x => x.NombreCuenta).HasMaxLength(150);
        builder.Property(x => x.TitularCuenta).HasMaxLength(150).IsRequired();
        builder.Property(x => x.NumeroCuenta).HasMaxLength(50);
        builder.Property(x => x.Clabe).HasMaxLength(18);
        builder.Property(x => x.Swift).HasMaxLength(11);
        builder.Property(x => x.CuentaContable).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Observaciones).HasMaxLength(500);

        builder.HasIndex(x => new { x.IdOrganizacion, x.Codigo }).IsUnique();
        builder.HasIndex(x => new { x.IdOrganizacion, x.Clabe })
            .IsUnique()
            .HasFilter("clabe IS NOT NULL AND fecha_eliminacion IS NULL");

        builder.HasOne(x => x.Organizacion).WithMany().HasForeignKey(x => x.IdOrganizacion).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.UnidadNegocio).WithMany().HasForeignKey(x => x.IdUnidadNegocio).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.Moneda).WithMany().HasForeignKey(x => x.IdMoneda).OnDelete(DeleteBehavior.Restrict);
    }
}
