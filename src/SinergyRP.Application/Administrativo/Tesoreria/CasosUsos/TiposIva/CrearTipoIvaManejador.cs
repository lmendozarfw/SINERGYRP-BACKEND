using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.TiposIva;

public sealed record CrearTipoIvaSolicitud(
    string Codigo,
    string Nombre,
    decimal Tasa
);

public record CrearTipoIvacomando(
    string Codigo,
    string Nombre,
    decimal Tasa
) : ISolicitud<Resultado<int>>;

public sealed class CrearTipoIvaManejador(
    ITipoIvaRepositorio repositorio,
    IUnitOfWork unitOfWork
) : IManejadorSolicitud<CrearTipoIvacomando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(CrearTipoIvacomando solicitud, CancellationToken ct)
    {
        if (await repositorio.ExistePorCodigo(solicitud.Codigo, ct))
        {
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un tipo de iva con ese código.");
        }
        var tipoIva = new TipoIva(
                solicitud.Codigo,
                solicitud.Nombre,
                solicitud.Tasa
            );
        await repositorio.AgregarAsync(tipoIva, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(tipoIva.Id);
    }
}
