using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Paises;

public sealed record ActualizarPaisSolicitud(int Id, string Codigo, string Nombre);

public sealed record ActualizarPaisComando(
    int Id, 
    string Codigo, 
    string Nombre
) : ISolicitud<Resultado<int>>;

public sealed class ActualizarPaisManejador(IPaisRepositorio repositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<ActualizarPaisComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(ActualizarPaisComando solicitud, CancellationToken ct)
    {
        var pais = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        if (pais is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "País no encontrado.");

        var codigo = solicitud.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(codigo, solicitud.Id, ct))
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un país con ese código.");

        pais.Actualizar(codigo, solicitud.Nombre);
        await repositorio.ActualizarAsync(pais, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(pais.Id);
    }
}
