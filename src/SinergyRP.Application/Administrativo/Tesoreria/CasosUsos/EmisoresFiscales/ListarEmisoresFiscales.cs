using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.EmisoresFiscales;

public sealed record ListarEmisoresFiscalesConsulta(
    ContextoOperacion Contexto,
    PaginacionDto Paginacion
) : ISolicitud<Resultado<IResultadoPaginado<EmisorFiscalDto>>>;

public sealed class ListarEmisoresFiscalesManejador(
    IEmisorFiscalRepositorio repositorio) : IManejadorSolicitud<ListarEmisoresFiscalesConsulta, Resultado<IResultadoPaginado<EmisorFiscalDto>>>
{
    public async Task<Resultado<IResultadoPaginado<EmisorFiscalDto>>> Ejecutar(ListarEmisoresFiscalesConsulta solicitud, CancellationToken ct)
    {
        var resultado = await repositorio.ObtenerAsync(solicitud.Contexto, solicitud.Paginacion, ct);
        return Resultado<IResultadoPaginado<EmisorFiscalDto>>.Ok(resultado.Mapear(EmisorFiscalDto.Desde));
    }
}
