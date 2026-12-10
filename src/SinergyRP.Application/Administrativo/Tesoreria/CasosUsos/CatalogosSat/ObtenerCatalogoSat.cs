using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.CatalogosSat;

public sealed record ObtenerCatalogoSatConsulta(string Catalogo, PaginacionDto Paginacion, string? Busqueda, bool SoloActivos)
    : ISolicitud<Resultado<IResultadoPaginado<EntradaCatalogoSat>>>;

public sealed class ObtenerCatalogoSatManejador(ICatalogosSatRepositorio repositorio)
    : IManejadorSolicitud<ObtenerCatalogoSatConsulta, Resultado<IResultadoPaginado<EntradaCatalogoSat>>>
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

    public async Task<Resultado<IResultadoPaginado<EntradaCatalogoSat>>> Ejecutar(ObtenerCatalogoSatConsulta solicitud, CancellationToken cancellationToken)
    {
        if (!Catalogos.TryGetValue(solicitud.Catalogo.Trim(), out var catalogo))
        {
            return Resultado<IResultadoPaginado<EntradaCatalogoSat>>.Falla(
                ErrorOperacion.Validacion,
                "Catálogo no reconocido. Use: formas-pago, metodos-pago, usos-cfdi, unidades-medida, productos-servicios, tipos-relacion, regimenes-fiscales.");
        }

        var pagina = await repositorio.ObtenerAsync(catalogo, solicitud.Paginacion, solicitud.Busqueda, solicitud.SoloActivos, cancellationToken);
        return Resultado<IResultadoPaginado<EntradaCatalogoSat>>.Ok(pagina);
    }
}
