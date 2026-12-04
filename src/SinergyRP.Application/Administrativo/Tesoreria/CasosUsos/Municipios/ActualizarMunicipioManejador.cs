using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Municipios;

public sealed record ActualizarMunicipioSolicitud(int Id, string Codigo, string Nombre, int IdEstado);
public sealed record ActualizarMunicipioComando(ActualizarMunicipioSolicitud Solicitud) : ISolicitud<ResultadoOperacion<int>>;

public sealed class ActualizarMunicipioManejador(IMunicipioRepositorio repositorio, IEstadoRepositorio estadoRepositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<ActualizarMunicipioComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(ActualizarMunicipioComando solicitud, CancellationToken ct)
    {
        var datos = solicitud.Solicitud;
        var municipio = await repositorio.ObtenerPorIdAsync(datos.Id, ct);
        if (municipio is null)
            return ResultadoOperacion<int>.Falla(ErrorOperacion.NoEncontrado, "Municipio no encontrado.");
        if (await estadoRepositorio.ObtenerPorIdAsync(datos.IdEstado, ct) is null)
            return ResultadoOperacion<int>.Falla(ErrorOperacion.NoEncontrado, "Estado no encontrado.");

        var codigo = datos.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(datos.IdEstado, codigo, datos.Id, ct))
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un municipio con ese código para el estado.");

        municipio.Actualizar(codigo, datos.Nombre, datos.IdEstado);
        await repositorio.ActualizarAsync(municipio, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(municipio.Id);
    }
}
