using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxp;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxp;

public sealed class CuentaBancariaProveedorConfiguracion : IEntityTypeConfiguration<CuentaBancariaProveedor>
{
    public void Configure(EntityTypeBuilder<CuentaBancariaProveedor> builder)
    {
        builder.ToTable("cuentas_bancarias_proveedor");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();
        builder.Property(x => x.ProveedorId).HasColumnName("id_proveedor").IsRequired();
        builder.Property(x => x.Banco).HasMaxLength(150).IsRequired();
        builder.Property(x => x.NombreCuenta).HasMaxLength(150);
        builder.Property(x => x.TitularCuenta).HasMaxLength(150);
        builder.Property(x => x.NumeroCuenta).HasMaxLength(50);
        builder.Property(x => x.Clabe).HasMaxLength(18);
        builder.Property(x => x.Swift).HasMaxLength(11);
        builder.Property(x => x.MonedaId).HasColumnName("id_moneda").IsRequired();
        builder.Property(x => x.Observaciones).HasMaxLength(500);
        builder.Property(x => x.Activo).HasDefaultValue(true);
        builder.HasIndex(x => x.ProveedorId);
        builder.HasOne(x => x.Moneda).WithMany().HasForeignKey(x => x.MonedaId).OnDelete(DeleteBehavior.Restrict);
    }
}
