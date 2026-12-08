using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Paises;

public sealed record ListarPaisesSelectorSolicitud(

) : ISolicitud<Resultado<ICollection<PaisSelectorDto>>>;

public sealed class ListarPaisesSelectorManejador(
    IPaisRepositorio repositorio
) : IManejadorSolicitud<ListarPaisesSelectorSolicitud, Resultado<ICollection<PaisSelectorDto>>>
{
    public async Task<Resultado<ICollection<PaisSelectorDto>>> Ejecutar(ListarPaisesSelectorSolicitud solicitud, CancellationToken ct)
    {
        var paises = await repositorio.ObtenerParaSelectorAsync(ct);
        var resultado = paises.Select(p => new PaisSelectorDto(p.Id, p.Nombre)).ToList();
        return Resultado<ICollection<PaisSelectorDto>>.Ok(resultado);
    }
}