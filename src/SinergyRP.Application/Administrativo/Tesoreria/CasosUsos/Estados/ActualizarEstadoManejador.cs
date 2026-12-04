using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Estados;

public sealed record ActualizarEstadoSolicitud(int Id, string Codigo, string Nombre, int IdPais);
public sealed record ActualizarEstadoComando(ActualizarEstadoSolicitud Solicitud) : ISolicitud<ResultadoOperacion<int>>;

public sealed class ActualizarEstadoManejador(IEstadoRepositorio repositorio, IPaisRepositorio paisRepositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<ActualizarEstadoComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(ActualizarEstadoComando solicitud, CancellationToken ct)
    {
        var datos = solicitud.Solicitud;
        var estado = await repositorio.ObtenerPorIdAsync(datos.Id, ct);
        if (estado is null)
            return ResultadoOperacion<int>.Falla(ErrorOperacion.NoEncontrado, "Estado no encontrado.");
        if (await paisRepositorio.ObtenerPorIdAsync(datos.IdPais, ct) is null)
            return ResultadoOperacion<int>.Falla(ErrorOperacion.NoEncontrado, "País no encontrado.");

        var codigo = datos.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(datos.IdPais, codigo, datos.Id, ct))
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un estado con ese código para el país.");

        estado.Actualizar(codigo, datos.Nombre, datos.IdPais);
        await repositorio.ActualizarAsync(estado, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(estado.Id);
    }
}
