using SinergyRP.Application.Administrativo.Tesoreria.Repositorios;
using SinergyRP.Application.Comun.Interfaces;
using SinergyRP.Application.Mediador;

namespace SinergyRP.Application.Administrativo.Tesoreria.CasosUsos.Monedas;

public sealed record ActualizarMonedaSolicitud(int Id, string Codigo, string Nombre, int Decimales);

public sealed record ActualizarMonedaComando(
    ContextoOperacion Contexto,
    int Id, 
    string Codigo, 
    string Nombre, 
    int Decimales
) : ISolicitud<Resultado<int>>;

public sealed class ActualizarMonedaManejador(IMonedaRepositorio repositorio, IUnitOfWork unitOfWork) : IManejadorSolicitud<ActualizarMonedaComando, Resultado<int>>
{
    public async Task<Resultado<int>> Ejecutar(ActualizarMonedaComando solicitud, CancellationToken ct)
    {
        var ctx = solicitud.Contexto;
        var moneda = await repositorio.ObtenerPorIdAsync(solicitud.Id, ctx.OrganizacionId, ct);
        if (moneda is null)
            return Resultado<int>.Falla(ErrorOperacion.NoEncontrado, "Moneda no encontrada.");

        var codigo = solicitud.Codigo.Trim().ToUpperInvariant();
        if (await repositorio.ExistePorCodigoAsync(ctx.OrganizacionId, codigo, solicitud.Id, ct))
            return Resultado<int>.Falla(ErrorOperacion.Duplicado, "Ya existe una moneda con ese código.");

        moneda.Actualizar(codigo, solicitud.Nombre, solicitud.Decimales, ctx.UsuarioId);
        await repositorio.ActualizarAsync(moneda, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return Resultado<int>.Ok(moneda.Id);
    }
}
