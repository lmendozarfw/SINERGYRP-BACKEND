using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.CatalogosSat;

public sealed record ListarCatalogosSatSelectorConsulta(string Catalogo)
    : ISolicitud<Resultado<ICollection<CatalogoSatSelectorDto>>>;

public sealed class ListarCatalogosSatSelectorManejador(ICatalogosSatRepositorio repositorio)
    : IManejadorSolicitud<ListarCatalogosSatSelectorConsulta, Resultado<ICollection<CatalogoSatSelectorDto>>>
{
    private static readonly Dictionary<string, CatalogoSat> Catalogos = new(StringComparer.OrdinalIgnoreCase)
    {
        ["formas-pago"] = CatalogoSat.FormasPago,
        ["metodos-pago"] = CatalogoSat.MetodosPago,
        ["usos-cfdi"] = CatalogoSat.UsosCfdi,
        ["unidades-medida"] = CatalogoSat.UnidadesMedida,
        ["productos-servicios"] = CatalogoSat.ProductosServicios,
        ["tipos-relacion"] = CatalogoSat.TiposRelacion,
        ["regimenes-fiscales"] = CatalogoSat.RegimenesFiscales
    };

    public async Task<Resultado<ICollection<CatalogoSatSelectorDto>>> Ejecutar(ListarCatalogosSatSelectorConsulta solicitud, CancellationToken ct)
    {
        if (!Catalogos.TryGetValue(solicitud.Catalogo.Trim(), out var catalogo))
        {
            return Resultado<ICollection<CatalogoSatSelectorDto>>.Falla(
                ErrorOperacion.Validacion,
                "Catálogo no reconocido. Use: formas-pago, metodos-pago, usos-cfdi, unidades-medida, productos-servicios, tipos-relacion, regimenes-fiscales.");
        }

        var opciones = await repositorio.ObtenerParaSelectorAsync(catalogo, ct);
        return Resultado<ICollection<CatalogoSatSelectorDto>>.Ok(opciones);
    }
}
