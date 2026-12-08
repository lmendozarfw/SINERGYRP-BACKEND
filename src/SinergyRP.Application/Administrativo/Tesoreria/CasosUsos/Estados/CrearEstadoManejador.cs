using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Estados;

public sealed record CrearEstadoSolicitud(string Codigo, string Nombre, int IdPais);
public sealed record CrearEstadoComando(CrearEstadoSolicitud Solicitud) : ISolicitud<Resultado<int>>;

public sealed class CrearEstadoManejador(IEstadoRepositorio repositorio, IPaisRepositorio paisRepositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<CrearEstadoComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(CrearEstadoComando solicitud, CancellationToken ct)
    {
        var datos = solicitud.Solicitud;
        if (await paisRepositorio.ObtenerPorIdAsync(datos.IdPais, ct) is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "País no encontrado.");

        var codigo = datos.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(datos.IdPais, codigo, ct))
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un estado con ese código para el país.");

        var estado = new Estado(codigo, datos.Nombre, datos.IdPais);
        repositorio.Agregar(estado);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(estado.Id);
    }
}
