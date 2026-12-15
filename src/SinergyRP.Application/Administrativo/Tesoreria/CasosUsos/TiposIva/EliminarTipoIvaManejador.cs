using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposIva;

public record EliminarTipoIvacomando(
    int Id
) : ISolicitud<Resultado<int>>;

public sealed class EliminarTipoIvaManejador(
    ITipoIvaRepositorio repositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<EliminarTipoIvacomando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(EliminarTipoIvacomando solicitud, CancellationToken ct)
    {
        var tipoIva = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        if (tipoIva is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Tipo de iva no encontrado.");
        }
        await repositorio.EliminarAsync(tipoIva, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(tipoIva.Id);
    }
}
