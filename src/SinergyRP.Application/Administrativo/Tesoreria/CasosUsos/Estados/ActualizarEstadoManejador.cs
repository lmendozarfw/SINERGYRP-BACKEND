using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Estados;

public sealed record ActualizarEstadoSolicitud(int Id, string Codigo, string Nombre, int IdPais);
public sealed record ActualizarEstadoComando(
    int Id,
    string Codigo, 
    string Nombre, 
    int IdPais
) : ISolicitud<Resultado<int>>;

public sealed class ActualizarEstadoManejador(IEstadoRepositorio repositorio, IPaisRepositorio paisRepositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<ActualizarEstadoComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(ActualizarEstadoComando solicitud, CancellationToken ct)
    {
        var estado = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        if (estado is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Estado no encontrado.");
        if (await paisRepositorio.ObtenerPorIdAsync(solicitud.IdPais, ct) is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "País no encontrado.");

        var codigo = solicitud.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(solicitud.IdPais, codigo, solicitud.Id, ct))
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un estado con ese código para el país.");

        estado.Actualizar(codigo, solicitud.Nombre, solicitud.IdPais);
        await repositorio.ActualizarAsync(estado, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(estado.Id);
    }
}
