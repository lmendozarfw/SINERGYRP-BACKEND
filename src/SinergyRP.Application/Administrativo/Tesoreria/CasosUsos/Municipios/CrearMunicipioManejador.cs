using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Municipios;

public sealed record CrearMunicipioSolicitud(string Codigo, string Nombre, int IdEstado);
public sealed record CrearMunicipioComando(
    string Codigo,
    string Nombre,
    int IdEstado
) : ISolicitud<Resultado<int>>;

public sealed class CrearMunicipioManejador(IMunicipioRepositorio repositorio, IEstadoRepositorio estadoRepositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<CrearMunicipioComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(CrearMunicipioComando solicitud, CancellationToken ct)
    {
        if (await estadoRepositorio.ObtenerPorIdAsync(solicitud.IdEstado, ct) is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Estado no encontrado.");

        var codigo = solicitud.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(solicitud.IdEstado, codigo, ct))
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un municipio con ese código para el estado.");

        var municipio = new Municipio(codigo, solicitud.Nombre, solicitud.IdEstado);
        repositorio.Agregar(municipio);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(municipio.Id);
    }
}
