using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Municipios;

public sealed record ActualizarMunicipioSolicitud(int Id, string Codigo, string Nombre, int IdEstado);
public sealed record ActualizarMunicipioComando(
    int Id,
    string Codigo,
    string Nombre,
    int IdEstado
) : ISolicitud<Resultado<int>>;

public sealed class ActualizarMunicipioManejador(IMunicipioRepositorio repositorio, IEstadoRepositorio estadoRepositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<ActualizarMunicipioComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(ActualizarMunicipioComando solicitud, CancellationToken ct)
    {
        var municipio = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        if (municipio is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Municipio no encontrado.");
        if (await estadoRepositorio.ObtenerPorIdAsync(solicitud.IdEstado, ct) is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Estado no encontrado.");

        var codigo = solicitud.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(solicitud.IdEstado, codigo, solicitud.Id, ct))
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un municipio con ese código para el estado.");

        municipio.Actualizar(codigo, solicitud.Nombre, solicitud.IdEstado);
        await repositorio.ActualizarAsync(municipio, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(municipio.Id);
    }
}
