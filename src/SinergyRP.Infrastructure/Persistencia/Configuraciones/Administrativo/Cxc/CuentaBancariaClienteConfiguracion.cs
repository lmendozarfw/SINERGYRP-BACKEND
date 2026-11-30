using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SinergyRP.Domain.Entidades.Administrativo.Cxc;

namespace SinergyRP.Infrastructure.Persistencia.Configuraciones.Administrativo.Cxc;

public sealed class CuentaBancariaClienteConfiguracion : IEntityTypeConfiguration<CuentaBancariaCliente>
{
    public void Configure(EntityTypeBuilder<CuentaBancariaCliente> builder)
    {
        builder.ToTable("cuentas_bancarias_cliente");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedOnAdd();

        builder.Property(x => x.ClienteId).HasColumnName("id_cliente").IsRequired();
        builder.Property(x => x.Banco).IsRequired();
        builder.Property(x => x.TitularCuenta).IsRequired();
        builder.Property(x => x.MonedaId).HasColumnName("id_moneda").IsRequired();
        builder.Property(x => x.Activo).IsRequired().HasDefaultValue(true);

        builder.HasIndex(x => x.ClienteId);

        builder.HasOne(x => x.Cliente)
            .WithMany(x => x.CuentasBancarias)
            .HasForeignKey(x => x.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Moneda)
            .WithMany()
            .HasForeignKey(x => x.MonedaId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
