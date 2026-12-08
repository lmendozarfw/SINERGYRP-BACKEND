using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Municipios;

public sealed record EliminarMunicipioComando(int Id) : ISolicitud<Resultado<int>>;

public sealed class EliminarMunicipioManejador(IMunicipioRepositorio repositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<EliminarMunicipioComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(EliminarMunicipioComando solicitud, CancellationToken ct)
    {
        var municipio = await repositorio.ObtenerPorIdAsync(solicitud.Id, ct);
        if (municipio is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Municipio no encontrado.");

        await repositorio.EliminarAsync(municipio, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(municipio.Id);
    }
}
