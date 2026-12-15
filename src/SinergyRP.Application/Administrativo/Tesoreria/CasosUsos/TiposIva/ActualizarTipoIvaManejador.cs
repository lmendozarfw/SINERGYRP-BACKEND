using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposIva;

public sealed record ActualizarTipoIvaSolicitud(
    string Codigo,
    string Nombre,
    decimal Tasa
);

public record ActualizarTipoIvacomando(
    int Id,
    string Codigo,
    string Nombre,
    decimal Tasa
) : ISolicitud<Resultado<int>>;

public sealed class ActualizarTipoIvaManejador(
    ITipoIvaRepositorio repositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<ActualizarTipoIvacomando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(ActualizarTipoIvacomando solicitud, CancellationToken ct)
    {
        var tipoIva = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        if (tipoIva is null)
        {
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "No se ha encontrado el tipo de iva.");
        }
        // Valdiar que no exista otro tipo de Iva con el mismo código
        if (await repositorio.ExistePorCodigoExceptoPropioAsync(solicitud.Id, solicitud.Codigo, ct))
        {
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un tipo de iva con ese código.");
        }
        tipoIva.Actualizar(
            solicitud.Codigo,
            solicitud.Nombre,
            solicitud.Tasa
        );
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(tipoIva.Id);
    }
}
