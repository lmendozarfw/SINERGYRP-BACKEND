using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Municipios;

public sealed record CrearMunicipioSolicitud(string Codigo, string Nombre, int IdEstado);
public sealed record CrearMunicipioComando(CrearMunicipioSolicitud Solicitud) : ISolicitud<ResultadoOperacion<int>>;

public sealed class CrearMunicipioManejador(IMunicipioRepositorio repositorio, IEstadoRepositorio estadoRepositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<CrearMunicipioComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(CrearMunicipioComando solicitud, CancellationToken ct)
    {
        var datos = solicitud.Solicitud;
        if (await estadoRepositorio.ObtenerPorIdAsync(datos.IdEstado, ct) is null)
            return ResultadoOperacion<int>.Falla(ErrorOperacion.NoEncontrado, "Estado no encontrado.");

        var codigo = datos.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(datos.IdEstado, codigo, ct))
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un municipio con ese código para el estado.");

        var municipio = new Municipio(codigo, datos.Nombre, datos.IdEstado);
        repositorio.Agregar(municipio);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(municipio.Id);
    }
}
