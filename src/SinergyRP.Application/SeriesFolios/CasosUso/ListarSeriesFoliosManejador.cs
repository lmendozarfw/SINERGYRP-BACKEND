using SinergyRP.Application.Comun.Paginacion;
using SinergyRP.Application.Mediador;

public sealed record ListarSeriesFoliosSolicitud();

public sealed record ListarSeriesFoliosConsulta(
    ContextoOperacion Contexto,
    PaginacionDto paginacion
) : ISolicitud<Resultado<IResultadoPaginado<SerieFolioDto>>>;

// public sealed class ListarSeriesFoliosManejador(
//     ISerieFolioRepositorio repositorio
// ) : IManejadorSolicitud<ListarSeriesFoliosConsulta, Resultado<IResultadoPaginado<SerieFolioDto>>>
// {
//     public async Task<Resultado<ICollection<SerieFolioDto>>> Ejecutar(ListarSeriesFoliosConsulta solicitud, CancellationToken ct)
//     {
//         var resultado = await repositorio.ObtenerAsync(solicitud.Contexto, solicitud.paginacion, ct);
//         return Resultado<IResultadoPaginado<SerieFolioDto>>.Ok(resultado.Mapear(Map));
//     }

//     public static SerieFolioDto Map(SerieFolio serie)
//     {
//         return new SerieFolioDto(
//             serie.Id,
//             serie.IdUnidadNegocio,
//             serie.UnidadNegocio.Nombre,
//             serie.TipoDocumento,
//             serie.Serie,
//             serie.SiguienteFolio,
//             serie.Activo
//         );
//     }
// }