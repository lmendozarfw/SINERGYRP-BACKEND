using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;
using SinergyRP.Domain.Entidades.Administrativo.Tesoreria;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Paises;

public sealed record CrearPaisComando(CrearPaisSolicitud Solicitud) : ISolicitud<ResultadoOperacion<int>>;

public sealed class CrearPaisManejador(IPaisRepositorio repositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<CrearPaisComando, ResultadoOperacion<int>>
{
    public async Task<ResultadoOperacion<int>> Ejecutar(CrearPaisComando solicitud, CancellationToken ct)
    {
        var datos = solicitud.Solicitud;
        var codigo = datos.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(codigo, ct))
            return ResultadoOperacion<int>.Falla(ErrorOperacion.Duplicado, "Ya existe un país con ese código.");

        var pais = new Pais(codigo, datos.Nombre, datos.CodigoMoneda);
        repositorio.Agregar(pais);
        await unitOfWork.SaveChangesAsync(ct);
        return ResultadoOperacion<int>.Ok(pais.Id);
    }
}
