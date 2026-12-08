using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Paises;

public sealed record ActualizarPaisComando(ActualizarPaisSolicitud Solicitud) : ISolicitud<Resultado<int>>;

public sealed class ActualizarPaisManejador(IPaisRepositorio repositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<ActualizarPaisComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(ActualizarPaisComando solicitud, CancellationToken ct)
    {
        var datos = solicitud.Solicitud;
        var pais = await repositorio.ObtenerPorIdAsync(datos.Id, ct);
        if (pais is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "País no encontrado.");

        var codigo = datos.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(codigo, datos.Id, ct))
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un país con ese código.");

        pais.Actualizar(codigo, datos.Nombre);
        await repositorio.ActualizarAsync(pais, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(pais.Id);
    }
}
