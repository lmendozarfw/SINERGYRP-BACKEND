using Microsoft.EntityFrameworkCore;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Infrastructure.Persistencia.Semillas;

public sealed class CatalogosImpuestosSatSemilla(ApplicationDbContext context) : ISemilla
{
    public async Task SembrarAsync(CancellationToken ct)
    {
        await SembrarImpuestosAsync(ct);
        await SembrarTiposFactorAsync(ct);
        await SembrarTasasCuotasAsync(ct);
    }

    private async Task SembrarImpuestosAsync(CancellationToken ct)
    {
        var impuestos = new[]
        {
            new { Codigo = "001", Nombre = "ISR", Retencion = true, Traslado = false },
            new { Codigo = "002", Nombre = "IVA", Retencion = true, Traslado = true },
            new { Codigo = "003", Nombre = "IEPS", Retencion = true, Traslado = true },
        };

        foreach (var i in impuestos)
        {
            var existe = await context.ImpuestosSat.AnyAsync(x => x.Codigo == i.Codigo, ct);
            if (!existe)
                context.ImpuestosSat.Add(new ImpuestoSat(i.Codigo, i.Nombre, i.Retencion, i.Traslado));
        }

        await context.SaveChangesAsync(ct);
    }

    private async Task SembrarTiposFactorAsync(CancellationToken ct)
    {
        var tipos = new[] { "Tasa", "Cuota", "Exento" };
        foreach (var codigo in tipos)
        {
            var existe = await context.TiposFactorSat.AnyAsync(x => x.Codigo == codigo, ct);
            if (!existe)
                context.TiposFactorSat.Add(new TipoFactorSat(codigo));
        }

        await context.SaveChangesAsync(ct);
    }

    private async Task SembrarTasasCuotasAsync(CancellationToken ct)
    {
        var impuestos = await context.ImpuestosSat.ToDictionaryAsync(x => x.Codigo, ct);
        var factores = await context.TiposFactorSat.ToDictionaryAsync(x => x.Codigo, ct);

        int IdImp(string codigo) => impuestos[codigo].Id;
        int IdFac(string codigo) => factores[codigo].Id;

        var registros = new[]
        {
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)0.000000m,  Imp = "002", Fac = "Tasa",  Traslado = true,  Retencion = false },
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)0.160000m,  Imp = "002", Fac = "Tasa",  Traslado = true,  Retencion = false },
            new { Tipo = "Rango", Min = (decimal?)0.000000m, Max = (decimal?)0.160000m,  Imp = "002", Fac = "Tasa",  Traslado = false, Retencion = true  },
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)0.080000m,  Imp = "002", Fac = "Tasa",  Traslado = true,  Retencion = false },
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)0.265000m,  Imp = "003", Fac = "Tasa",  Traslado = true,  Retencion = true  },
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)0.300000m,  Imp = "003", Fac = "Tasa",  Traslado = true,  Retencion = true  },
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)0.530000m,  Imp = "003", Fac = "Tasa",  Traslado = true,  Retencion = true  },
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)0.500000m,  Imp = "003", Fac = "Tasa",  Traslado = true,  Retencion = true  },
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)1.600000m,  Imp = "003", Fac = "Tasa",  Traslado = true,  Retencion = true  },
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)0.304000m,  Imp = "003", Fac = "Tasa",  Traslado = true,  Retencion = true  },
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)0.250000m,  Imp = "003", Fac = "Tasa",  Traslado = true,  Retencion = true  },
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)0.090000m,  Imp = "003", Fac = "Tasa",  Traslado = true,  Retencion = true  },
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)0.080000m,  Imp = "003", Fac = "Tasa",  Traslado = true,  Retencion = true  },
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)0.070000m,  Imp = "003", Fac = "Tasa",  Traslado = true,  Retencion = true  },
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)0.060000m,  Imp = "003", Fac = "Tasa",  Traslado = true,  Retencion = true  },
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)0.030000m,  Imp = "003", Fac = "Tasa",  Traslado = true,  Retencion = false },
            new { Tipo = "Fijo",  Min = (decimal?)null,      Max = (decimal?)0.000000m,  Imp = "003", Fac = "Tasa",  Traslado = true,  Retencion = false },
            new { Tipo = "Rango", Min = (decimal?)0.000000m, Max = (decimal?)72.160500m, Imp = "003", Fac = "Cuota", Traslado = true,  Retencion = true  },
            new { Tipo = "Rango", Min = (decimal?)0.000000m, Max = (decimal?)0.350000m,  Imp = "001", Fac = "Tasa",  Traslado = false, Retencion = true  },
        };

        foreach (var r in registros)
        {
            var impuestoId = IdImp(r.Imp);
            var factorId = IdFac(r.Fac);
            var existe = await context.TasasCuotasSat.AnyAsync(x =>
                x.Tipo == r.Tipo &&
                x.ValorMinimo == r.Min &&
                x.ValorMaximo == r.Max &&
                x.ImpuestoSatId == impuestoId &&
                x.TipoFactorSatId == factorId &&
                x.AplicaTraslado == r.Traslado &&
                x.AplicaRetencion == r.Retencion, ct);

            if (!existe)
            {
                context.TasasCuotasSat.Add(new TasaCuotaSat(
                    r.Tipo, r.Min, r.Max, impuestoId, factorId, r.Traslado, r.Retencion));
            }
        }

        await context.SaveChangesAsync(ct);
    }
}
