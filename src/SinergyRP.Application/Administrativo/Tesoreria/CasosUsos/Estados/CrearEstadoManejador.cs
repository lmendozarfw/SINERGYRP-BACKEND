using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Estados;

public sealed record CrearEstadoSolicitud(string Codigo, string Nombre, int IdPais);
public sealed record CrearEstadoComando(CrearEstadoSolicitud Solicitud) : ISolicitud<ResultadoOperacion<int>>;

public sealed class CrearEstadoManejador(IEstadoRepositorio repositorio, IPaisRepositorio paisRepositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<CrearEstadoComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(CrearEstadoComando solicitud, CancellationToken ct)
    {
        var datos = solicitud.Solicitud;
        if (await paisRepositorio.ObtenerPorIdAsync(datos.IdPais, ct) is null)
            return ResultadoOperacion<int>.Falla(ErrorOperacion.NoEncontrado, "País no encontrado.");

        var codigo = datos.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(datos.IdPais, codigo, ct))
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un estado con ese código para el país.");

        var estado = new Estado(codigo, datos.Nombre, datos.IdPais);
        repositorio.Agregar(estado);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(estado.Id);
    }
}
