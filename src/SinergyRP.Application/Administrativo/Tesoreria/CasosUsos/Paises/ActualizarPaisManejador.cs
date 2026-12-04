using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Paises;

public sealed record ActualizarPaisComando(ActualizarPaisSolicitud Solicitud) : ISolicitud<ResultadoOperacion<int>>;

public sealed class ActualizarPaisManejador(IPaisRepositorio repositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<ActualizarPaisComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(ActualizarPaisComando solicitud, CancellationToken ct)
    {
        var datos = solicitud.Solicitud;
        var pais = await repositorio.ObtenerPorIdAsync(datos.Id, ct);
        if (pais is null)
            return ResultadoOperacion<int>.Falla(ErrorOperacion.NoEncontrado, "País no encontrado.");

        var codigo = datos.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(codigo, datos.Id, ct))
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un país con ese código.");

        pais.Actualizar(codigo, datos.Nombre, datos.CodigoMoneda);
        await repositorio.ActualizarAsync(pais, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(pais.Id);
    }
}
